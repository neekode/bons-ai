// Runs inside the single-file browser build and in the Node test suite.
// No imports, external storage, file reads or requests in the browser.
export function projectId(name) {
  let id = name.normalize("NFD").toLowerCase().replace(/\p{Mn}/gu, "")
    .replace(/[^a-z0-9]+/g, "-").replace(/^-/, "").slice(0, 48).replace(/-$/, "");
  if (!id) {
    // Match the Windows fallback exactly, including UTF-16 surrogate pairs.
    id = "project-" + name.slice(0, 6).split("").map(c => c.charCodeAt(0).toString(16).padStart(4, "0")).join("");
  }
  return /^(con|prn|aux|nul|com[0-9]|lpt[0-9])$/.test(id) ? "project-" + id : id;
}

export const words = value => (value.match(/\S+/gu) || []).length;

function field(value = "", limit) {
  const text = value.trim();
  if (text.length > limit) throw Error("Shorten the text in this field.");
  if (/\bsk-[a-z0-9_-]{16,}/i.test(text)) throw Error("Remove the possible API key from the project details.");
  if (/[\uD800-\uDFFF]/u.test(text)) throw Error("Remove the incomplete character from this field.");
  return text.replace(/\s+/gu, " ");
}

export function workspace(input, starter) {
  const values = {
    name: field(input.name, 80),
    description: field(input.description, 4000),
    first: field(input.first, 240),
    limits: field(input.limits, 240)
  };
  const { name } = values;
  if (!name) throw Error("Give your project a name.");
  if (words(values.description) > 100) throw Error("Keep the description to 100 words or fewer.");
  const id = projectId(name);
  const project = "projects/" + id;
  const map = {
    formatVersion: 1, id, name,
    roots: [{ id: "main", path: "." }],
    places: [{ id, kind: "node", name, root: "main", path: project, work: "README.md" }]
  };
  const copy = starter.en;
  const files = { ...starter.files };
  files["README.md"] = copy.links.replaceAll("{project}", project) + files["README.md"];
  files["workspace.json"] = JSON.stringify(map, null, 2) + "\n";
  files[project + "/AGENTS.md"] = copy.rules;
  files[project + "/README.md"] = copy.notes.replace(/\{([a-z]+)\}/g, (_, key) =>
    values[key] ? values[key].replace(/[\\`*_\[\]<>#~|]/g, "\\$&") : copy[key]);
  const prompt = copy.prompt.replace("{node}", id).replace("{workspace}", id);
  return { id, files, prompt };
}

// A small, uncompressed ZIP for the reviewed text files. No extractor, metadata,
// external links or user-supplied paths. Field order follows PKWARE APPNOTE 4.3.
export function zip({ id, files }, created = new Date()) {
  if (!/^[a-z0-9]+(-[a-z0-9]+)*$/.test(id)) throw Error("Invalid folder name.");
  const utf8 = new TextEncoder();
  const records = [], directory = [];
  const year = Math.max(1980, Math.min(2107, created.getFullYear()));
  const date = ((year - 1980) << 9) | ((created.getMonth() + 1) << 5) | created.getDate();
  const time = (created.getHours() << 11) | (created.getMinutes() << 5) | (created.getSeconds() >> 1);
  let offset = 0, size = 0;
  function header(...fields) {
    // Each field is a 16-bit value, or [value] for a 32-bit value, little endian.
    const data = new Uint8Array(fields.reduce((n, field) => n + (Array.isArray(field) ? 4 : 2), 0));
    const view = new DataView(data.buffer);
    let i = 0;
    for (const field of fields) {
      if (Array.isArray(field)) { view.setUint32(i, field[0], true); i += 4; }
      else { view.setUint16(i, field, true); i += 2; }
    }
    return data;
  }
  const entries = Object.entries(files);
  if (!entries.length || entries.length > 1024) throw Error("Unexpected starter size.");
  for (const [path, text] of entries) {
    if (!/^[a-zA-Z0-9._/-]+$/.test(path) || path.split("/").some(p => !p || p === "." || p === ".." || /^\.git$/i.test(p))) {
      throw Error("Invalid starter filename.");
    }
    const filename = utf8.encode(id + "/" + path);
    const body = utf8.encode(text);
    if (filename.length > 1024 || offset + body.length > 16 * 1024 * 1024) throw Error("Starter exceeds the portable size limit.");
    let crc = 0xffffffff;
    for (const byte of body) {
      crc ^= byte;
      for (let bit = 0; bit < 8; bit++) crc = (crc >>> 1) ^ ((crc & 1) ? 0xedb88320 : 0);
    }
    // Version 2.0, UTF-8 flag, stored, creation time and date, CRC, sizes, name, no extras.
    const common = [20, 0x800, 0, time, date, [~crc], [body.length], [body.length], filename.length, 0];
    const local = header([0x04034b50], ...common);
    const central = header([0x02014b50], 20, ...common, 0, 0, 0, [0], [offset]);
    records.push(local, filename, body);
    directory.push(central, filename);
    offset += local.length + filename.length + body.length;
    size += central.length + filename.length;
  }
  const end = header([0x06054b50], 0, 0, entries.length, entries.length, [size], [offset], 0);
  return new Blob([...records, ...directory, end], { type: "application/zip" });
}

export function start(starter) {
  const element = id => document.getElementById(id);
  const form = element("setup");
  const result = element("result");
  const save = element("save");
  const project = element("project");
  const description = element("description");
  const submit = element("download");
  const problem = element("problem");
  let url;
  function preview() {
    const count = words(description.value);
    const name = project.value.trim().replace(/\s+/gu, " ");
    element("counter").textContent = count + " / 100 words";
    element("counter").classList.toggle("over", count > 100);
    element("destination").textContent = name ? projectId(name) + ".zip" : "Your project name becomes the folder name.";
    submit.disabled = count > 100;
    problem.textContent = count > 100 ? "Shorten the description to 100 words or fewer." : "";
  }
  form.addEventListener("input", preview);
  form.addEventListener("submit", event => {
    event.preventDefault();
    try {
      const output = workspace({
        name: project.value, description: description.value,
        first: element("first").value, limits: element("limits").value
      }, starter);
      if (url) URL.revokeObjectURL(url);
      url = URL.createObjectURL(zip(output));
      save.href = url;
      save.download = output.id + ".zip";
      element("filename").textContent = save.download;
      element("notes").textContent = "projects/" + output.id + "/README.md";
      element("prompt").value = output.prompt;
      form.hidden = true;
      result.hidden = false;
      element("ready").focus();
      save.click();
    } catch (error) {
      problem.textContent = error.message;
      problem.focus();
    }
  });
  element("edit").addEventListener("click", () => {
    if (url) URL.revokeObjectURL(url);
    url = undefined;
    save.removeAttribute("href");
    result.hidden = true;
    form.hidden = false;
    element("copied").textContent = "";
    project.focus();
  });
  element("copy").addEventListener("click", async () => {
    const prompt = element("prompt");
    try {
      await navigator.clipboard.writeText(prompt.value);
      element("copied").textContent = "Copied. Paste into the agent’s chat.";
    } catch {
      prompt.focus();
      prompt.select();
      element("copied").textContent = "Press ⌘C or Ctrl+C to copy.";
    }
  });
  element("fallback").hidden = true;
  preview();
}
