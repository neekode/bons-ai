// Maintainer tool. The generated file works on its own, without a web server.
import { createHash } from "node:crypto";
import { lstatSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";

const here = import.meta.dirname;
const repo = dirname(here);
const read = file => new TextDecoder("utf-8", { fatal: true }).decode(readFileSync(file)).replace(/\r\n/g, "\n");

export function loadStarter() {
  const { files, en } = JSON.parse(read(join(here, "starter.json")));
  if (new Set(files).size !== files.length || !["LICENSE", "AGENTS.md", "README.md", "workspace.schema.json"].every(p => files.includes(p))) {
    throw Error("Review the starter file list.");
  }
  const bundled = {};
  for (const file of files) {
    let path = repo;
    for (const part of file.split("/")) {
      if (!/^[a-z0-9._-]+$/i.test(part) || [".", "..", ".git"].includes(part.toLowerCase())) throw Error("Invalid starter path.");
      path = join(path, part);
      if (lstatSync(path).isSymbolicLink()) throw Error("Linked starter path: " + file);
    }
    if (!lstatSync(path).isFile()) throw Error("Expected file: " + file);
    bundled[file] = read(path);
  }
  return { files: bundled, en };
}

// Reuse the original vector paths. Only the Path elements in our two drawings
// use this small subset of XAML. No application code or XAML runs in the page.
function paths(file) {
  const art = read(join(here, file));
  const color = value => {
    if (!value) return "none";
    if (value === "{StaticResource Rock}") return "url(#rock)";
    if (!/^#[a-f0-9]{6}([a-f0-9]{2})?$/i.test(value)) throw Error("Unexpected art color");
    return value.length === 9 ? "#" + value.slice(3) + value.slice(1, 3) : value;
  };
  const elements = [...art.matchAll(/<Path\s([^>]+)\/>/g)];
  if (!elements.length) throw Error("No paths in " + file);
  return elements.map(([, attributes]) => {
    const attr = Object.fromEntries([...attributes.matchAll(/(\w+)="([^"]*)"/g)].map(m => m.slice(1)));
    if (!attr.Data || !/^[MLHVCSQTAZ0-9, .+-]+$/i.test(attr.Data)) throw Error("Unexpected art path");
    const extra = attr.StrokeDashArray ? ' stroke-dasharray="1 6"' : "";
    const round = attr.StrokeLineJoin ? ' stroke-linejoin="round"' : "";
    return '<path fill="' + color(attr.Fill) + '" stroke="' + color(attr.Stroke) +
      '" stroke-width="' + Number(attr.StrokeThickness || 1) + '" opacity="' + Number(attr.Opacity || 1) +
      '" d="' + attr.Data + '"' + extra + round + '/>';
  }).join("\n");
}

export function buildPage() {
  const icon = '<svg viewBox="0 0 64 64" aria-hidden="true"><rect width="64" height="64" rx="17" fill="#202339"/>' +
    paths("Icon.xaml") + "</svg>";
  const scene = `<svg viewBox="0 0 360 380" aria-hidden="true">
    <defs>
      <linearGradient id="sun" x2=".1" y2="1">
        <stop stop-color="#ffdbaa"/><stop offset=".52" stop-color="#fe9292"/><stop offset="1" stop-color="#9f66aa"/>
      </linearGradient>
      <linearGradient id="rock" x1=".5" x2=".48" y2="1">
        <stop stop-color="#44345f"/><stop offset=".57" stop-color="#28223f"/><stop offset="1" stop-color="#171b30"/>
      </linearGradient>
      <radialGradient id="shadow"><stop stop-color="#3f7ead" stop-opacity=".38"/><stop offset="1" stop-color="#252846" stop-opacity="0"/></radialGradient>
    </defs>
    <circle fill="url(#sun)" cx="199.5" cy="138.5" r="77.5"/>
    <ellipse fill="url(#shadow)" cx="180" cy="340" rx="130" ry="28"/>
    ${paths("Scene.xaml")}
  </svg>`;
  const data = JSON.stringify(loadStarter()).replaceAll("<", "\\u003c");
  const script = read(join(here, "portable.mjs")) + "\nstart(" + data + ");\n";
  if (/<\/script/i.test(script)) throw Error("Unexpected script delimiter.");
  const integrity = createHash("sha256").update(script).digest("base64");
  return read(join(here, "portable.html")).replace("<!-- ICON -->", icon).replace("<!-- SCENE -->", scene)
    .replace("__HASH__", integrity).replace("<!-- CODE -->", () => '<script type="module">' + script + "</script>");
}

if (import.meta.main) {
  const dist = join(here, "dist");
  const output = join(dist, "bons-ai.html");
  mkdirSync(dist, { recursive: true });
  if (lstatSync(dist).isSymbolicLink() || lstatSync(output, { throwIfNoEntry: false })?.isSymbolicLink()) {
    throw Error("Use a direct build destination.");
  }
  writeFileSync(output, buildPage(), "utf8");
  console.log("Built " + output);
}
