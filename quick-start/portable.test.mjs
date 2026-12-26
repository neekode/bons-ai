import { strict as assert } from "node:assert";
import { createHash } from "node:crypto";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { crc32 } from "node:zlib";
import { buildPage, loadStarter } from "./build-portable.mjs";
import { projectId, words, workspace, zip } from "./portable.mjs";

const starter = loadStarter();
const sample = { name: "Garden Club", description: "A seed library.", first: "Lend one of three packets.", limits: "Use fictional names." };

test("shared cases keep their names, folder IDs and localized notes", () => {
  const cases = JSON.parse(readFileSync(new URL("./cases.json", import.meta.url), "utf8"));
  for (const { name, id, description } of cases) {
    const output = workspace({ name, description }, starter);
    assert.equal(output.id, id);
    assert.equal(JSON.parse(output.files["workspace.json"]).places[0].name, name);
    assert.ok(output.files["projects/" + id + "/README.md"].includes(description));
  }
});

test("standalone page has only its inline script, an intact policy and embedded artwork", () => {
  const html = buildPage();
  assert.equal(html, buildPage());
  const blocks = [...html.matchAll(/<script type="module">([\s\S]*?)<\/script>/g)];
  assert.equal(blocks.length, 1);
  const script = blocks[0][1];
  const digest = createHash("sha256").update(script).digest("base64");
  assert.ok(html.includes("script-src 'sha256-" + digest + "'"));
  assert.ok(html.includes("connect-src 'none'"));
  assert.ok(html.includes("form-action 'none'"));
  const layout = html.slice(0, blocks[0].index);
  assert.doesNotMatch(layout, /<(img|iframe|link|script)\b|type="password"/i);
  assert.equal((layout.match(/<svg /g) || []).length, 2);
  assert.ok((layout.match(/<path /g) || []).length >= 40);
  assert.equal(html.includes("__HASH__"), false);
  const data = JSON.parse(script.split("\nstart(").at(-1).trim().slice(0, -2));
  assert.deepEqual(data, starter);
});

test("map, handoff and optional prompt share a stable identity", () => {
  const { id, files, prompt } = workspace(sample, starter);
  const map = JSON.parse(files["workspace.json"]);
  assert.equal(id, "garden-club");
  assert.equal(map.formatVersion, 1);
  assert.deepEqual(map.roots, [{ id: "main", path: "." }]);
  const node = map.places[0];
  assert.equal(node.id, map.id);
  assert.equal(node.name, sample.name);
  assert.equal(node.path, "projects/" + id);
  assert.ok(files["README.md"].includes("(" + node.path + "/README.md)"));
  assert.equal(files[node.path + "/AGENTS.md"], starter.en.rules);
  for (const text of Object.values(sample)) assert.ok(files[node.path + "/" + node.work].includes(text));
  assert.match(prompt, /garden-club.*Leave files and sessions unchanged/);
  assert.equal(Object.keys(files).length, Object.keys(starter.files).length + 3);
  assert.ok(!starter.files["workspace.json"]);
  assert.equal(files.LICENSE, starter.files.LICENSE);
  assert.ok(!Object.keys(files).some(f => f.startsWith("quick-start/") || f.endsWith(".exe")));
});

test("names stay readable across scripts and no name controls archive paths", () => {
  assert.equal(projectId("Café Club & Co."), "cafe-club-co");
  assert.equal(projectId("Cafe\u0301 Club & Co."), "cafe-club-co");
  assert.equal(projectId("../outside"), "outside");
  assert.equal(projectId("CON"), "project-con");
  for (const name of ["Bibliothèque", "種の図書館", "مكتبة البذور", "🌱", "A".repeat(80)]) {
    const { id, files } = workspace({ name }, starter);
    assert.match(id, /^[a-z0-9]+(-[a-z0-9]+)*$/);
    assert.ok(id.length <= 48);
    assert.equal(JSON.parse(files["workspace.json"]).name, name);
    assert.ok(files["projects/" + id + "/README.md"].startsWith("# " + name + "\n"));
  }
});

test("only template placeholders expand and private text stays out of the prompt", () => {
  const generated = workspace({ name: "{first} <seed>", first: "# Heading\n[private](example)" }, starter);
  const note = generated.files["projects/" + generated.id + "/README.md"];
  assert.ok(note.includes("{first} \\<seed\\>"));
  assert.ok(note.includes("\\# Heading \\[private\\](example)"));
  assert.ok(note.includes(starter.en.limits));
  assert.doesNotMatch(generated.prompt, /private/);
});

test("both sides of the description limit, empty input and likely secrets", () => {
  const full = "seed\t".repeat(100);
  assert.equal(words(full), 100);
  assert.doesNotThrow(() => workspace({ ...sample, description: full }, starter));
  assert.throws(() => workspace({ ...sample, description: full + "extra" }, starter), /100/);
  assert.throws(() => workspace({ name: "  " }, starter), /project a name/);
  assert.throws(() => workspace({ name: "\ud800" }, starter), /incomplete/);
  for (const key of Object.keys(sample)) {
    assert.throws(() => workspace({ ...sample, [key]: "sk-" + "x".repeat(28) }, starter), /API key/);
  }
});

test("ZIP directory offsets, local entries, UTF-8 text and independent CRCs all agree", async () => {
  const data = workspace({ ...sample, description: "種と苗 🌱 · حديقة" }, starter);
  const bytes = Buffer.from(await zip(data, new Date(2026, 11, 24, 15, 6, 2)).arrayBuffer());
  const end = bytes.length - 22;
  const u16 = n => bytes.readUInt16LE(n);
  const u32 = n => bytes.readUInt32LE(n);
  assert.equal(u32(end), 0x06054b50);
  assert.equal(u16(end + 10), Object.keys(data.files).length);
  let central = u32(end + 16);
  assert.equal(central + u32(end + 12), end);
  const expected = new Set(Object.keys(data.files));
  for (let i = 0; i < u16(end + 10); i++) {
    assert.equal(u32(central), 0x02014b50);
    const local = u32(central + 42);
    assert.equal(u32(local), 0x04034b50);
    assert.equal(u16(local + 6), 0x800);
    assert.equal(u16(local + 8), 0);
    assert.equal(u16(local + 10), (15 << 11) | (6 << 5) | 1);
    assert.equal(u16(local + 12), (46 << 9) | (12 << 5) | 24);
    const length = u16(central + 28);
    const name = bytes.toString("utf8", central + 46, central + 46 + length);
    assert.equal(bytes.toString("utf8", local + 30, local + 30 + length), name);
    assert.ok(name.startsWith("garden-club/") && !name.includes(".."));
    const relative = name.slice("garden-club/".length);
    assert.ok(expected.delete(relative));
    const start = local + 30 + length;
    const body = bytes.subarray(start, start + u32(central + 24));
    assert.equal(u32(local + 14), crc32(body));
    assert.equal(u32(central + 16), crc32(body));
    assert.equal(body.toString("utf8"), data.files[relative]);
    central += 46 + length;
  }
  assert.equal(central, end);
  assert.equal(expected.size, 0);
});

test("unexpected ZIP entries never become local paths", () => {
  for (const path of ["../work", "/private", "a/../b", "C:/temp", "a\\b", ".git/config"]) {
    assert.throws(() => zip({ id: "demo", files: { [path]: "test" } }), /filename/);
  }
  assert.throws(() => zip({ id: "x/y", files: {} }), /folder/);
});
