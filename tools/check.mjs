// Resolve a portable map using the filesystem and local Git metadata only.
import { ok as requireThat } from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { lstatSync, readdirSync, readFileSync, realpathSync } from "node:fs";
import { dirname, join, relative, resolve } from "node:path";

const stat = path => lstatSync(path, { throwIfNoEntry: false });

function index(rows, label) {
  requireThat(Array.isArray(rows), `Expected a list of ${label} entries`);
  const byId = new Map();
  for (const row of rows) {
    const id = row?.id;
    requireThat(typeof id === "string" && /^[a-z0-9]+(-[a-z0-9]+)*$/.test(id),
      `Invalid ${label} ID`);
    requireThat(!byId.has(id), `Duplicate ${label} ID: ${id}`);
    if (label !== "root") {
      requireThat(typeof row.name === "string" && row.name.trim(), `Missing name: ${id}`);
    }
    byId.set(id, row);
  }
  return byId;
}

function parts(path, allowRoot = true) {
  if (allowRoot && path === ".") return [];
  requireThat(typeof path === "string" && path.split("/").every(part =>
    part && part !== "." && part !== ".." && part.toLowerCase() !== ".git" &&
    !/[<>:"|?*\\\x00-\x1f]/.test(part) && !/[ .]$/.test(part) &&
    !/^(con|prn|aux|nul|(?:com|lpt)[1-9¹²³]) *(\.|$)/i.test(part)),
    "Expected a portable relative path without traversal or Git metadata");
  return path.split("/");
}

function validate(map) {
  requireThat(map && typeof map === "object" && !Array.isArray(map), "Expected a workspace object");
  requireThat(!Object.hasOwn(map, "formatVersion") || map.formatVersion === 1,
    "Unsupported formatVersion. Use a compatible reader before following routes.");
  index([map], "workspace");
  const roots = index(map.roots, "root");
  const places = index(map.places, "place");
  const agents = index(map.agents === undefined ? [] : map.agents, "agent");
  const parents = { sector: [], zone: ["sector"], node: ["sector", "zone"] };
  requireThat(map.roots.filter(r => r.path === ".").length === 1,
    "Exactly one root must refer to the map directory (.)");
  for (const root of roots.values()) {
    if (root.path !== undefined) parts(root.path);
    requireThat(root.optional === undefined || typeof root.optional === "boolean",
      `Invalid optional flag: ${root.id}`);
  }
  for (const p of places.values()) {
    requireThat(typeof p.kind === "string" && Object.hasOwn(parents, p.kind),
      `Unknown kind: ${p.id}`);
    if (p.parent !== undefined) {
      requireThat(parents[p.kind].includes(places.get(p.parent)?.kind),
        `Invalid parent: ${p.id}`);
    }
    if (p.kind === "node") {
      requireThat(p.guide === undefined, `Put a shared guide on a Sector or Zone: ${p.id}`);
      requireThat(roots.has(p.root), `Unknown root: ${p.id}`);
      parts(p.path);
      parts(p.work, false);
    } else {
      requireThat(!["root", "path", "work"].some(key => Object.hasOwn(p, key)),
        `Only a Node has a work route: ${p.id}`);
      if (p.guide !== undefined) parts(p.guide, false);
    }
  }
  for (const a of agents.values()) {
    requireThat(places.has(a.home), `Unknown agent home: ${a.id}`);
    const links = a.links === undefined ? [] : a.links;
    requireThat(Array.isArray(links) && new Set(links).size === links.length &&
      links.every(id => places.get(id)?.kind === "node"), `Invalid work links: ${a.id}`);
  }
  // Compare each directory segment, including shared prefixes and work files.
  // Keep original spellings for lookup. Never silently redirect a route.
  const spellings = new Map();
  function register(root, ...paths) {
    let prefix = root;
    for (const path of paths) {
      for (const part of parts(path)) {
        prefix += "/" + part.normalize("NFC").toLowerCase();
        const previous = spellings.get(prefix);
        requireThat(previous === undefined || previous === part, "Conflicting case or Unicode spelling in routes");
        spellings.set(prefix, part);
      }
    }
  }
  const local = map.roots.find(r => r.path === ".").id;
  for (const r of roots.values()) if (r.path !== undefined) register(local, r.path);
  for (const p of places.values()) {
    if (p.guide !== undefined) register(local, p.guide);
    if (p.kind === "node") register(p.root, p.path, p.work);
  }
  return roots;
}

// On a case-insensitive volume, a successful stat alone can hide a broken portable path.
const entries = new Map();
function verifySpelling(directory, name) {
  if (!entries.has(directory)) entries.set(directory, readdirSync(directory));
  const matches = entries.get(directory).filter(item => item.normalize("NFC") === name.normalize("NFC"));
  requireThat(matches.length === 1, `Check exact filename case or Unicode spelling: ${name}`);
}

// Only an explicit local binding can select a directory outside the map.
function locate(base, path, { file = false, optional = false, checkout = false } = {}) {
  let current = base;
  const segments = parts(path, !file);
  for (const [i, segment] of segments.entries()) {
    current = join(current, segment);
    const entry = stat(current);
    if (!entry && optional) return;
    requireThat(entry && !entry.isSymbolicLink(), `Missing or linked path: ${path}`);
    verifySpelling(dirname(current), segment);
    const lastFile = file && i === segments.length - 1;
    requireThat(lastFile ? entry.isFile() : entry.isDirectory(), `Wrong path type: ${path}`);
    if (!lastFile && !checkout) {
      requireThat(!stat(join(current, ".git")), `Crossed Git boundary: ${path}`);
      const guidance = stat(join(current, "AGENTS.md"));
      requireThat(!guidance || guidance.isFile(), `Invalid or linked AGENTS.md: ${path}`);
      if (guidance) verifySpelling(current, "AGENTS.md");
    }
  }
  return current;
}

function gitRoot(cwd) {
  requireThat(!process.env.GIT_DIR && !process.env.GIT_WORK_TREE,
    "Run without Git directory overrides to verify the real checkout");
  const git = spawnSync("git", ["--no-optional-locks", "-C", cwd, "rev-parse", "--show-toplevel"],
    { encoding: "utf8", env: { ...process.env, LC_ALL: "C" } });
  if (git.error?.code === "ENOENT") throw new Error("Install Git or check the routes manually.");
  if (git.error) throw git.error;
  if (git.status === 0) return realpathSync(git.stdout.trimEnd());
  if (git.stderr.includes("not a git repository") && !stat(join(cwd, ".git"))) return null;
  throw new Error("Git could not identify the checkout. Check ownership and access.");
}

function check(filename, args, mapOnly) {
  requireThat(stat(filename)?.isFile(), "Select a local map file, e.g. workspace.example.json");
  const map = JSON.parse(new TextDecoder("utf-8", { fatal: true }).decode(readFileSync(filename)));
  const roots = validate(map);
  if (mapOnly) {
    requireThat(!args.length, "Do not supply local bindings with --map-only");
    console.log("Map v1 structure and references checked. Local files, Git and providers were not checked.");
    return;
  }
  const base = realpathSync(dirname(resolve(filename)));
  const selected = new Map();
  for (const arg of args) {
    const [id, ...rest] = arg.split("=");
    const path = rest.join("=");
    requireThat(path && roots.has(id) && roots.get(id).path === undefined &&
      !selected.has(id), "Bind an external root once with id=path");
    selected.set(id, resolve(path));
  }

  const available = new Map();
  const seen = new Set();
  for (const { id, path, optional } of roots.values()) {
    const dir = path === undefined
      ? selected.get(id)
      : locate(base, path, { checkout: true, optional });
    if (!dir && optional) {
      console.log(`Unavailable optional root: ${id}`);
      continue;
    }
    requireThat(dir, `Missing binding for ${id}. Supply ${id}=path`);
    requireThat(stat(dir)?.isDirectory(), `Missing or linked checkout: ${id}`);
    const actual = realpathSync(dir);
    requireThat(!seen.has(actual), `Repeated checkout: ${id}`);
    seen.add(actual);
    const top = gitRoot(actual);
    requireThat(top ? relative(top, actual) === "" : path === ".", `Wrong Git root: ${id}`);
    const guidance = stat(join(actual, "AGENTS.md"));
    if (!guidance) {
      requireThat(path !== ".", `Missing root AGENTS.md: ${id}`);
      console.warn(`${id}: no checkout AGENTS.md. Review the project's existing instructions.`);
    } else {
      requireThat(guidance.isFile(), `Invalid or linked root AGENTS.md: ${id}`);
      verifySpelling(actual, "AGENTS.md");
    }
    available.set(id, actual);
    console.log(`Root ${id}: ${top ? "Git" : "files only"}`);
  }

  for (const place of map.places) {
    if (place.guide !== undefined) locate(base, place.guide, { file: true });
  }
  const nodes = map.places.filter(p => p.kind === "node");
  let checked = 0;
  for (const node of nodes) {
    const root = available.get(node.root);
    const project = `${map.id}/${node.id}`;
    if (!root) {
      console.log(`Unavailable project: ${project} (needs ${node.root})`);
      continue;
    }
    const route = `${project} -> ${node.root} / ${node.path} / ${node.work}`;
    console.log(`Checking ${route}`);
    const dir = locate(root, node.path);
    locate(dir, node.work, { file: true });
    if (node.path !== "." && !stat(join(dir, "AGENTS.md"))) {
      console.warn(`${node.id}: no Node AGENTS.md. Check the parent guidance.`);
    }
    checked++;
  }
  console.log(`Checked ${checked}/${nodes.length} Node routes. No provider access tested.`);
}

try {
  const mapOnly = process.argv[2] === "--map-only";
  const [filename = "workspace.json", ...args] = process.argv.slice(mapOnly ? 3 : 2);
  check(filename, args, mapOnly);
} catch (error) {
  const reason = error instanceof SyntaxError ? "Invalid JSON. Check the selected map." : error.message;
  console.error("Map check failed:", reason);
  process.exitCode = 1;
}
