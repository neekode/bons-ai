import { strict as assert } from "node:assert";
import { execFileSync, spawnSync } from "node:child_process";
import {
  mkdirSync, mkdtempDisposableSync, readdirSync, readFileSync, realpathSync, renameSync,
  symlinkSync, writeFileSync,
} from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { test } from "node:test";

const checker = join(import.meta.dirname, "check.mjs");
const starter = dirname(import.meta.dirname);
const read = path => readFileSync(path, "utf8");
const guide = read(join(starter, "docs", "workspace.md"));
const example = guide.split("```json")[1].split("```")[0];

function inspect(cwd, ...args) {
  return spawnSync(process.execPath, [checker, ...args], { cwd, encoding: "utf8" });
}

function fixture(t) {
  assert.ok(!process.env.GIT_DIR && !process.env.GIT_WORK_TREE, "Remove Git directory overrides");
  const parent = realpathSync(tmpdir());
  const temp = mkdtempDisposableSync(join(parent, "workspace-check-"));
  t.after(() => {
    assert.equal(dirname(temp.path), parent);
    assert.equal(realpathSync(temp.path), temp.path);
    temp.remove();
  });
  const base = join(temp.path, "Garden Club");
  const project = join(base, "projects", "seeds");
  mkdirSync(project, { recursive: true });
  writeFileSync(join(base, "AGENTS.md"), "Read the project.");
  writeFileSync(join(project, "AGENTS.md"), "Keep member details private.");
  writeFileSync(join(project, "README.md"), "Check one loan.");
  const map = JSON.parse(example);
  function run(...args) {
    const path = join(base, "workspace.json");
    const content = JSON.stringify(map);
    writeFileSync(path, content);
    const result = inspect(base, "workspace.json", ...args);
    assert.equal(read(path), content);
    return result;
  }
  return { base, project, map, run };
}

function gitInit(path) {
  execFileSync("git", ["init", "--quiet", "--template=", path]);
}

function fails(result, pattern) {
  assert.equal(result.status, 1, result.stdout);
  assert.match(result.stderr, pattern);
}

test("the bundled practice map reaches every example", () => {
  const result = inspect(starter, "workspace.example.json");
  assert.equal(result.status, 0, result.stderr);
  assert.equal(result.stderr, "");
  for (const id of ["files", "magic", "automation"]) {
    assert.ok(result.stdout.includes(`practice/${id} ->`));
  }
  assert.match(result.stdout, /3\/3 Node routes/);
});

test("v1 is explicit for new maps, compatible with the original and read-only on unknown versions", t => {
  const { base, map, run } = fixture(t);
  assert.equal(map.formatVersion, 1);
  assert.equal(JSON.parse(read(join(starter, "workspace.example.json"))).formatVersion, 1);
  const before = run();
  assert.equal(before.status, 0);
  delete map.formatVersion;
  map["example.org/note"] = { text: "Preserve this extension." };
  assert.equal(run().stdout, before.stdout);
  for (const version of [2, "1", true, null]) {
    map.formatVersion = version;
    map.places[0].path = "../never-follow";
    const result = run();
    fails(result, /Unsupported formatVersion/);
    assert.equal(result.stdout, "");
  }
  assert.equal(JSON.parse(read(join(base, "workspace.json")))["example.org/note"].text, "Preserve this extension.");
});

test("map-only checks work with no Git or target folders and still check references", t => {
  const { base, map } = fixture(t);
  const path = join(base, "workspace.json");
  function run(...args) {
    writeFileSync(path, JSON.stringify(map));
    return spawnSync(process.execPath, [checker, "--map-only", path, ...args],
      { cwd: base, encoding: "utf8", env: { ...process.env, PATH: "", GIT_DIR: "do-not-use" } });
  }
  map.roots.push({ id: "external" });
  Object.assign(map.places[0], { root: "external", path: "missing" });
  const ok = run();
  assert.equal(ok.status, 0, ok.stderr);
  assert.match(ok.stdout, /Local files, Git and providers were not checked/);
  fails(run("external=.."), /bindings/);
  map.places[0].root = "no-such-root";
  fails(run(), /Unknown root/);
});

test("translations leave the route intact and a mismatched filename fails on every platform", t => {
  const { map, run } = fixture(t);
  const original = run();
  for (const label of ["Bibliothèque de graines", "種の図書館", "مكتبة البذور", "Semente 🌱"]) {
    map.places[0].name = label;
    const translated = run();
    assert.equal(translated.status, 0, translated.stderr);
    assert.equal(translated.stdout, original.stdout);
  }
  map.places[0].work = "readme.md";
  fails(run(), /filename case|Missing or linked/);
});

test("case and canonical Unicode collisions are caught before local lookup", t => {
  const { map, run } = fixture(t);
  const other = { ...map.places[0], id: "tools", path: "Projects/tools" };
  map.places.push(other);
  fails(run(), /Conflicting case or Unicode/);
  map.places[0].path = "café/seeds";
  other.path = "cafe\u0301/tools";
  fails(run(), /Conflicting case or Unicode/);
});

test("invalid UTF-8, null collections and ambiguous group routes are rejected", t => {
  const { base, map, run } = fixture(t);
  const file = join(base, "workspace.json");
  writeFileSync(file, Buffer.concat([Buffer.from('{"name":"'), Buffer.from([0xff]), Buffer.from('"}')]));
  fails(inspect(base), /utf-?8|encoded data/i);
  map.agents = null;
  fails(run(), /agent entries/);
  map.agents = [{ id: "reader", name: "Reader", home: "seeds", links: null }];
  fails(run(), /work links/);
  delete map.agents;
  map.places.push({ id: "garden", kind: "zone", name: "Garden", work: "README.md" });
  fails(run(), /Only a Node/);
});

test("the quick start leads to the same handoff after moving the workspace", t => {
  const { base, project, map, run } = fixture(t);
  const command = "init new root [your project name]";
  for (const file of ["README.md", "AGENTS.md", "docs/workflow.md", "docs/workspace.md"]) {
    assert.ok(read(join(starter, file)).includes(command), file);
  }
  const quick = read(join(starter, "QUICK-SETUP.md"));
  const node = map.places[0];
  assert.ok(quick.includes(command.replace("[your project name]", map.name)));
  assert.ok(quick.includes(`context ${node.name}`));
  const first = run();
  assert.equal(first.status, 0, first.stderr);
  const handoff = "One of three packets on loan. Two left. Next, check a return.";
  writeFileSync(join(project, "README.md"), handoff);
  const moved = join(dirname(base), "Another location");
  assert.equal(realpathSync(base), base);
  renameSync(base, moved);
  const second = inspect(moved);
  assert.equal(second.status, 0, second.stderr);
  assert.equal(second.stdout, first.stdout);
  const reopened = JSON.parse(read(join(moved, "workspace.json")));
  const route = reopened.places.find(p => p.id === node.id);
  assert.equal(read(join(moved, route.path, route.work)), handoff);
});

test("the documented map works without Git history, then in a checkout", t => {
  const { base, project, run } = fixture(t);
  assert.match(run().stdout, /files only/);
  gitInit(base);
  const before = execFileSync("git", ["-C", base, "status", "--porcelain"]);
  const first = run();
  assert.equal(first.status, 0, first.stderr);
  assert.match(first.stdout, /garden-club\/seeds/);
  assert.equal(run().stdout, first.stdout);
  assert.deepEqual(execFileSync("git", ["-C", base, "status", "--porcelain"]), before);
  assert.equal(read(join(project, "README.md")), "Check one loan.");
});

test("regrouping and renaming preserve the route and agent work link", t => {
  const { map, run } = fixture(t);
  const node = map.places[0];
  const before = run();
  assert.equal(before.status, 0, before.stderr);
  map.places.push(
    { id: "garden", name: "Garden", kind: "zone", parent: "household" },
    { id: "household", name: "Household", kind: "sector" },
  );
  node.name = "Seed loans";
  node.parent = "garden";
  map.agents = [
    { id: "one", name: "Guide", home: "garden", links: ["seeds"] },
    { id: "two", name: "Guide", home: "seeds" },
  ];
  const after = run();
  assert.equal(after.status, 0, after.stderr);
  assert.equal(after.stdout, before.stdout);
  map.agents[0].home = "missing";
  fails(run(), /Unknown agent home/);
});

test("a virtual group can share an existing guide without moving any project", t => {
  const { base, map, run } = fixture(t);
  const group = { id: "garden", kind: "zone", name: "Garden", guide: "lending.md" };
  map.places[0].parent = group.id;
  map.places.push(group);
  fails(run(), /Missing or linked path: lending.md/);
  writeFileSync(join(base, group.guide), "Only use fictional loans.");
  const result = run();
  assert.equal(result.status, 0, result.stderr);
  assert.match(result.stdout, /garden-club\/seeds/);
  group.guide = "../other.md";
  fails(run(), /relative path/);
});

test("distinguish missing Node guidance from a missing root agreement", t => {
  const { base, project, run } = fixture(t);
  renameSync(join(project, "AGENTS.md"), join(project, "other.md"));
  const partial = run();
  assert.equal(partial.status, 0);
  assert.match(partial.stderr, /no Node AGENTS.md/);
  renameSync(join(base, "AGENTS.md"), join(base, "other.md"));
  fails(run(), /Missing root AGENTS.md: main/);
});

test("a missing checkout cannot fall back to a same-name project or plain folder", t => {
  const { base, map, run } = fixture(t);
  gitInit(base);
  map.roots.push({ id: "catalog", path: "repos/catalog", optional: true });
  map.places.push({ ...map.places[0], id: "loans", root: "catalog", path: "." });
  const partial = run();
  assert.equal(partial.status, 0, partial.stderr);
  assert.match(partial.stdout, /Unavailable optional root: catalog/);
  assert.match(partial.stdout, /Unavailable project: garden-club\/loans \(needs catalog\)/);
  assert.match(partial.stdout, /Checking garden-club\/seeds/);
  assert.doesNotMatch(partial.stdout, /Checking garden-club\/loans/);
  assert.match(partial.stdout, /1\/2 Node routes/);
  const repo = join(base, "repos", "catalog");
  mkdirSync(repo, { recursive: true });
  fails(run(), /Wrong Git root/);
  gitInit(repo);
  writeFileSync(join(repo, "AGENTS.md"), "Read locally.");
  writeFileSync(join(repo, "README.md"), "Catalog");
  const complete = run();
  assert.equal(complete.status, 0, complete.stderr);
  assert.doesNotMatch(complete.stdout, /Unavailable/);
  assert.match(complete.stdout, /2\/2 Node routes/);
  assert.match(complete.stdout, /garden-club\/loans/);
});

test("an adopted checkout without local instructions warns and stays untouched", t => {
  const { base, map, run } = fixture(t);
  const catalog = join(dirname(base), "Catalog");
  gitInit(catalog);
  writeFileSync(join(catalog, "README.md"), "Review pending.");
  map.roots.push({ id: "catalog" });
  map.places.push({ ...map.places[0], id: "loans", root: "catalog", path: "." });
  const before = readdirSync(catalog);
  const result = run("catalog=../Catalog");
  assert.equal(result.status, 0, result.stderr);
  assert.match(result.stdout, /2\/2 Node routes/);
  assert.match(result.stderr, /catalog: no checkout AGENTS.md/);
  assert.deepEqual(readdirSync(catalog), before);
  assert.equal(read(join(catalog, "README.md")), "Review pending.");
  symlinkSync(base, join(catalog, "AGENTS.md"), "junction");
  fails(run("catalog=../Catalog"), /Invalid or linked root AGENTS.md/);
});

test("a moved external checkout needs a new local binding, preserving the Node ID", t => {
  const { base, project, map, run } = fixture(t);
  map.roots.push({ id: "catalog" });
  Object.assign(map.places[0], { root: "catalog", path: "." });
  const outside = join(dirname(base), "external");
  renameSync(project, outside);
  gitInit(outside);
  fails(run(), /Missing binding/);
  const first = run("catalog=../external");
  assert.equal(first.status, 0, first.stderr);
  renameSync(outside, join(dirname(base), "moved"));
  fails(run("catalog=../external"), /ENOENT|missing/i);
  assert.equal(run("catalog=../moved").stdout, first.stdout);
  fails(run("main=.."), /Bind an external root/);
});

test("nested repositories, absent work homes and linked directories fail closed", t => {
  const { base, project, map, run } = fixture(t);
  gitInit(base);
  map.places[0].work = "missing.md";
  fails(run(), /Missing or linked/);
  map.places[0].work = "README.md";
  symlinkSync(project, join(base, "alias"), "junction");
  map.places[0].path = "alias";
  fails(run(), /Missing or linked/);
  map.places[0].path = "projects/seeds";
  gitInit(project);
  fails(run(), /Crossed Git boundary/);
});

test("invalid IDs, hierarchy, bindings and paths fail before lookup", t => {
  const { map, run } = fixture(t);
  const node = map.places[0];
  map.places.push(node);
  fails(run(), /Duplicate place ID/);
  map.places.pop();
  node.parent = node.id;
  fails(run(), /Invalid parent/);
  delete node.parent;
  node.root = "unknown";
  fails(run(), /Unknown root/);
  node.root = "main";
  map.agents = [{ id: "guide", name: "Guide", home: node.id, links: ["absent"] }];
  fails(run(), /Invalid work links/);
  delete map.agents;
  for (const path of ["../secret", "C:/seeds", "/tmp", ".git/config", "one\\two",
    "COM1.txt", "com¹.txt", "LPT²", "NUL .md", "x?", "end.", "trailing "]) {
    node.path = path;
    fails(run(), /relative path/);
  }
});
