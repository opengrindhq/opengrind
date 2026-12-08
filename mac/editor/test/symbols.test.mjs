import assert from "node:assert/strict";
import { readFileSync, readdirSync, statSync } from "node:fs";
import { dirname, join, relative } from "node:path";
import { describe, it } from "node:test";
import { fileURLToPath } from "node:url";

import { EditorState, Text } from "@codemirror/state";

import { matchRange } from "../src/find.js";
import { MAX_USAGES, ProjectSymbols, RECOUNT_DELAY_MS, usageLabel } from "../src/symbolNav.js";
import { SymbolIndex, analyze, declarationStart, locate } from "../src/symbols.js";

function index(files) {
  const symbols = new SymbolIndex();
  symbols.sync(Object.entries(files).map(([path, text]) => [path, { key: text, text: () => text }]));
  return symbols;
}

/** The offset of the `nth` `needle` in `text`, plus `into`. */
function at(text, needle, nth = 0, into = 1) {
  let pos = -1;
  for (let i = 0; i <= nth; i += 1) pos = text.indexOf(needle, pos + 1);
  assert.notEqual(pos, -1, `no ${needle}`);
  return pos + into;
}

const where = (symbols, target) => `${target.path}:${locate(symbols.file(target.path), target.from).line}`;

const JAVA = {
  "src/Repo.java": `package app;
import java.util.List;
public interface Repo {
    @Query("select a from A a") // findOverlaps in a comment
    List<Slot> findOverlaps(Long doctorId);
}
`,
  "src/Slot.java": `package app;
public record Slot(int start, int end) {
    public Slot {
        if (end < start) throw new IllegalArgumentException("findOverlaps");
    }
    public boolean overlaps(Slot other) { return start < other.end() && other.start() < end; }
    static Slot of(int start) { return new Slot(start, start + 30); }
}
`,
  "src/Service.java": `package app;
import app.Slot;
public class Service extends Base {
    private final Repo repo;
    public Service(Repo repo) { this.repo = repo; }
    public boolean book(Long id, Slot slot) {
        Slot other = Slot.of(3);
        int repo = 1;
        return repo > 0 && this.repo.findOverlaps(id).isEmpty() && slot.overlaps(other) && helper();
    }
    boolean helper() { return true; }
}
`,
  "src/Base.java": `package app;
public class Base {
    boolean audit() { return List.of(1).isEmpty(); }
}
`,
};

describe("symbols: Java", () => {
  const symbols = index(JAVA);
  const service = JAVA["src/Service.java"];

  it("goes from a call through a field to the method on the field's type", () => {
    const found = symbols.definitions("src/Service.java", at(service, "findOverlaps"));
    assert.deepEqual(found.targets.map((t) => where(symbols, t)), ["src/Repo.java:5"]);
    assert.equal(found.targets[0].kind, "method");
    assert.equal(found.targets[0].container, "Repo");
  });

  it("goes from a class's static call to the class's method", () => {
    const found = symbols.definitions("src/Service.java", at(service, "Slot.of") + 5);
    assert.deepEqual(found.targets.map((t) => `${t.container}.${t.name}`), ["Slot.of"]);
  });

  it("finds a local before a field of the same name, and a parameter's type for its method", () => {
    const local = symbols.definitions("src/Service.java", at(service, "repo > 0"));
    assert.equal(local.targets[0].kind, "local");
    assert.equal(locate(symbols.file("src/Service.java"), local.targets[0].from).line, 8);
    const overlaps = symbols.definitions("src/Service.java", at(service, "overlaps(other)"));
    assert.deepEqual(overlaps.targets.map((t) => `${t.container}.${t.name}`), ["Slot.overlaps"]);
  });

  it("means the class, not its constructor, by a type's name", () => {
    const found = symbols.definitions("src/Service.java", at(service, "Slot other"));
    assert.deepEqual(found.targets.map((t) => `${t.kind} ${t.name}`), ["record Slot"]);
  });

  it("finds a method of the class itself", () => {
    const found = symbols.definitions("src/Service.java", at(service, "helper()"));
    assert.deepEqual(found.targets.map((t) => where(symbols, t)), ["src/Service.java:11"]);
  });

  it("says a declaration is one, with no targets", () => {
    const found = symbols.definitions("src/Repo.java", at(JAVA["src/Repo.java"], "findOverlaps(Long"));
    assert.equal(found.declaration.kind, "method");
    assert.deepEqual(found.targets, []);
  });

  it("finds no name in a comment or a string", () => {
    assert.equal(symbols.definitions("src/Repo.java", at(JAVA["src/Repo.java"], "findOverlaps in")), null);
    assert.equal(symbols.definitions("src/Slot.java", at(JAVA["src/Slot.java"], "findOverlaps")), null);
  });

  it("lists uses in code across files, never declarations, imports, comments or strings", () => {
    const found = symbols.usages("src/Repo.java", at(JAVA["src/Repo.java"], "findOverlaps(Long"));
    assert.deepEqual(found.hits.map((h) => where(symbols, h)), ["src/Service.java:9"]);
    const slot = symbols.usages("src/Slot.java", at(JAVA["src/Slot.java"], "Slot("));
    assert.ok(!slot.hits.some((h) => h.path === "src/Service.java" && locate(symbols.file(h.path), h.from).line === 2), "the import is no use");
  });

  it("keeps a local's uses to its function", () => {
    const found = symbols.usages("src/Service.java", at(service, "repo > 0"));
    assert.deepEqual(found.hits.map((h) => where(symbols, h)), ["src/Service.java:9"]);
  });

  it("counts uses above classes and methods, not constructors", () => {
    const counted = symbols.counted("src/Slot.java").map((d) => d.name);
    assert.deepEqual(counted, ["Slot", "overlaps", "of"]);
    assert.equal(symbols.counts().get("overlaps"), 1);
    assert.equal(symbols.counts().get("findOverlaps"), 1);
    assert.equal(symbols.counts().get("of"), 1, "List.of is no use of Slot.of");
  });
});

const PYTHON = {
  "clinic/queries/appointments.py": `def doctor_overlaps(doctor_id, start, end):
    return []
`,
  "clinic/util/time_range.py": `class TimeRange:
    def __init__(self, start, end):
        self.start = start
        self.end = end

    def overlaps(self, other: "TimeRange") -> bool:
        return self.start < other.end
`,
  "clinic/util/__init__.py": "",
  "clinic/services/booking.py": `"""Booking: doctor_overlaps is checked here."""
from clinic.queries import appointments
from clinic.util.time_range import TimeRange as Range
from ..util import time_range


def book(doctor, start, end):
    slot = Range(start, end)
    # doctor_overlaps again, in a comment
    if appointments.doctor_overlaps(doctor.id, slot.start, slot.end):
        return None
    return [s for s in [slot] if s.overlaps(time_range.TimeRange(start, end))]
`,
};

describe("symbols: Python", () => {
  const symbols = index(PYTHON);
  const booking = PYTHON["clinic/services/booking.py"];

  it("goes through `from package import module` to the module's function", () => {
    const found = symbols.definitions("clinic/services/booking.py", at(booking, "doctor_overlaps(doctor"));
    assert.deepEqual(found.targets.map((t) => where(symbols, t)), ["clinic/queries/appointments.py:1"]);
  });

  it("goes from a module's name to its file", () => {
    const found = symbols.definitions("clinic/services/booking.py", at(booking, "appointments.doctor"));
    assert.equal(found.targets[0].kind, "module");
    assert.equal(found.targets[0].path, "clinic/queries/appointments.py");
  });

  it("follows an import with `as`, and a relative one", () => {
    const named = symbols.definitions("clinic/services/booking.py", at(booking, "Range(start"));
    assert.deepEqual(named.targets.map((t) => `${t.kind} ${t.name}`), ["class TimeRange"]);
    const relative = symbols.definitions("clinic/services/booking.py", at(booking, "TimeRange(start"));
    assert.deepEqual(relative.targets.map((t) => where(symbols, t)), ["clinic/util/time_range.py:1"]);
  });

  it("finds a method by name when the object's type is unknown", () => {
    const found = symbols.definitions("clinic/services/booking.py", at(booking, "overlaps(time"));
    assert.deepEqual(found.targets.map((t) => `${t.container}.${t.name}`), ["TimeRange.overlaps"]);
  });

  it("finds `self.start` as the field the constructor set", () => {
    const found = symbols.definitions("clinic/util/time_range.py", at(PYTHON["clinic/util/time_range.py"], "start < other"));
    assert.deepEqual(found.targets.map((t) => where(symbols, t)), ["clinic/util/time_range.py:3"]);
  });

  it("keeps a comprehension's and a function's locals to the function", () => {
    const found = symbols.usages("clinic/services/booking.py", at(booking, "slot = "));
    assert.equal(found.hits.length, 3);
    assert.ok(found.hits.every((h) => h.path === "clinic/services/booking.py"));
  });

  it("leaves out the docstring and the comment", () => {
    const found = symbols.usages("clinic/queries/appointments.py", 5);
    assert.deepEqual(found.hits.map((h) => where(symbols, h)), ["clinic/services/booking.py:10"]);
  });

  it("counts no `__init__`", () => {
    assert.deepEqual(symbols.counted("clinic/util/time_range.py").map((d) => d.name), ["TimeRange", "overlaps"]);
  });
});

const EXPRESS = {
  "src/errors.js": `class ApiError extends Error {
  static conflict(message) { return new ApiError(409, message); }
}
module.exports = { ApiError };
`,
  "src/util/text.js": `function blankToNull(value) { return value ? value : null; }
exports.blankToNull = blankToNull;
`,
  "src/repositories/appointments.js": `class AppointmentRepository {
  async doctorOverlaps(doctorId, start, end) { return []; }
}
module.exports = AppointmentRepository;
`,
  "src/services/appointments.js": `const { ApiError } = require('../errors');
const text = require('../util/text');

class AppointmentService {
  constructor({ appointments }) { Object.assign(this, { appointments }); }
  async book(data) {
    if ((await this.appointments.doctorOverlaps(data.doctorId, 'doctorOverlaps')).length) throw ApiError.conflict('taken');
    return text.blankToNull(data.reason) ?? this.check(data);
  }
  check(data) { const check = (x) => x; return check(data); }
}
module.exports = { AppointmentService };
`,
};

describe("symbols: JavaScript", () => {
  const symbols = index(EXPRESS);
  const service = EXPRESS["src/services/appointments.js"];

  it("finds a method by name through `this.appointments`", () => {
    const found = symbols.definitions("src/services/appointments.js", at(service, "doctorOverlaps"));
    assert.deepEqual(found.targets.map((t) => where(symbols, t)), ["src/repositories/appointments.js:2"]);
  });

  it("goes through a destructured `require` to the class, and its static method", () => {
    const cls = symbols.definitions("src/services/appointments.js", at(service, "ApiError.conflict"));
    assert.deepEqual(cls.targets.map((t) => `${t.kind} ${t.name}`), ["class ApiError"]);
    const method = symbols.definitions("src/services/appointments.js", at(service, "conflict"));
    assert.deepEqual(method.targets.map((t) => where(symbols, t)), ["src/errors.js:2"]);
  });

  it("goes through a module's `require` to its export", () => {
    const found = symbols.definitions("src/services/appointments.js", at(service, "blankToNull"));
    assert.deepEqual(found.targets.map((t) => where(symbols, t)), ["src/util/text.js:1"]);
  });

  it("finds the class's own method through `this`, and a local before it", () => {
    const method = symbols.definitions("src/services/appointments.js", at(service, "this.check") + 5);
    assert.deepEqual(method.targets.map((t) => where(symbols, t)), ["src/services/appointments.js:10"]);
    const local = symbols.definitions("src/services/appointments.js", at(service, "check(data);", 1));
    assert.equal(local.targets[0].kind, "local");
  });

  it("leaves the string out of the uses", () => {
    const found = symbols.usages("src/repositories/appointments.js", at(EXPRESS["src/repositories/appointments.js"], "doctorOverlaps"));
    assert.deepEqual(found.hits.map((h) => where(symbols, h)), ["src/services/appointments.js:7"]);
  });
});

describe("symbols: the index", () => {
  it("reads a file again only when its key changes", () => {
    const symbols = new SymbolIndex();
    let reads = 0;
    const file = (text) => ({ key: text, text: () => (reads += 1, text) });
    symbols.sync([["a.py", file("def f():\n    pass\n")]]);
    symbols.file("a.py");
    symbols.sync([["a.py", file("def f():\n    pass\n")]]);
    symbols.file("a.py");
    assert.equal(reads, 1);
    const before = symbols.generation;
    symbols.sync([["a.py", file("def g():\n    pass\n")]]);
    assert.equal(symbols.file("a.py").declarations[0].name, "g");
    assert.ok(symbols.generation > before);
    symbols.sync([]);
    assert.equal(symbols.file("a.py"), null);
  });

  it("has no symbols for another language", () => {
    assert.equal(analyze("int main() {}", "cpp"), null);
    assert.equal(index({ "README.md": "# Title" }).definitions("README.md", 3), null);
  });

  it("locates an offset as a line, a UTF-16 column and the line's text", () => {
    const symbols = analyze("a = 1\r\nb = 'é😀'\nc = b\n", "python");
    assert.deepEqual(locate(symbols, 0), { line: 1, column: 0, text: "a = 1" });
    assert.deepEqual(locate(symbols, symbols.text.indexOf("c =") + 4), { line: 3, column: 4, text: "c = b" });
    assert.equal(locate(symbols, symbols.text.indexOf("b =")).text, "b = 'é😀'");
  });

  it("starts a declaration at its annotations or decorators", () => {
    const java = analyze("class A {\n    @Override\n    public String toString() { return \"\"; }\n}\n", "java");
    const method = java.declarations.find((d) => d.name === "toString");
    assert.equal(locate(java, declarationStart(java, method)).line, 2);
    const python = analyze("class A:\n    @property\n    def name(self):\n        return 1\n", "python");
    const name = python.declarations.find((d) => d.name === "name");
    assert.equal(locate(python, declarationStart(python, name)).line, 2);
  });
});

describe("symbols: the clinic app", () => {
  const root = join(dirname(fileURLToPath(import.meta.url)), "../../../catalog/apps/clinic");
  const load = (stack) => {
    const files = {};
    const walk = (dir) => {
      for (const name of readdirSync(dir)) {
        const path = join(dir, name);
        if (statSync(path).isDirectory()) walk(path);
        else files[relative(join(root, stack), path)] = readFileSync(path, "utf8");
      }
    };
    walk(join(root, stack));
    return files;
  };
  const cases = [
    ["spring-boot", "src/main/java/com/example/clinic/service/AppointmentService.java", "findDoctorOverlaps", "src/main/java/com/example/clinic/repository/AppointmentRepository.java", "src/main/java/com/example/clinic/util/TimeRange.java"],
    ["django", "clinic/services/appointments.py", "doctor_overlaps", "clinic/queries/appointments.py", "clinic/util/time_range.py"],
    ["express", "src/services/appointments.js", "doctorOverlaps", "src/repositories/appointments.js", "src/util/time-range.js"],
  ];
  for (const [stack, service, method, repository, timeRange] of cases) {
    it(`${stack}: the repository's method from the service, and every use of overlaps`, () => {
      const files = load(stack);
      const symbols = index(files);
      const found = symbols.definitions(service, at(files[service], method));
      assert.deepEqual(found.targets.map((t) => t.path), [repository]);
      const uses = symbols.usages(timeRange, at(files[timeRange], "overlaps("));
      assert.equal(uses.hits.length, 5);
      assert.ok(uses.hits.length < MAX_USAGES);
    });
  }
});

describe("symbolNav", () => {
  it("says how many uses", () => {
    assert.equal(usageLabel(0), "No usages");
    assert.equal(usageLabel(1), "1 usage");
    assert.equal(usageLabel(12), "12 usages");
  });

  it("puts a count line above each counted declaration of the file on screen, only when turned on", () => {
    const text = "class A:\n    @property\n    def name(self):\n        return 1\n\n\ndef use(a):\n    return a.name\n";
    const state = EditorState.create({ doc: text });
    const posted = [];
    const symbols = new ProjectSymbols({ docs: () => new Map([["a.py", state.doc]]), active: () => "a.py", post: (m) => posted.push(m) });
    const view = { dispatch() {}, plugin: () => null, state };
    assert.equal(symbols.lenses(state).size, 0);
    symbols.setEnabled(true, view);
    const lines = [];
    const counts = [];
    symbols.lenses(state).between(0, text.length, (from, _to, deco) => {
      lines.push(state.doc.lineAt(from).number);
      counts.push(deco.spec.widget.count);
    });
    assert.deepEqual(lines, [1, 2, 7]);
    assert.deepEqual(counts, [0, 1, 0]);
  });

  it("sends Find usages to the app with each hit's line and column", () => {
    const text = "def f():\n    return 1\n\nx = f() + f()\n";
    const state = EditorState.create({ doc: text, selection: { anchor: 5 } });
    const posted = [];
    const symbols = new ProjectSymbols({ docs: () => new Map([["m.py", state.doc]]), active: () => "m.py", post: (m) => posted.push(m) });
    const view = { dispatch() {}, plugin: () => null, state };
    assert.equal(symbols.findUsages(view), false);
    symbols.setEnabled(true, view);
    assert.equal(symbols.findUsages(view), true);
    assert.deepEqual(posted, [
      { type: "usages", name: "f", hits: [
        { path: "m.py", line: 4, column: 4, length: 1, text: "x = f() + f()" },
        { path: "m.py", line: 4, column: 10, length: 1, text: "x = f() + f()" },
      ] },
    ]);
  });

  it("sends a definition with where it came from", () => {
    const text = "def f():\n    return 1\n\nx = f()\n";
    const state = EditorState.create({ doc: text, selection: { anchor: text.lastIndexOf("f()") } });
    const posted = [];
    const symbols = new ProjectSymbols({ docs: () => new Map([["m.py", state.doc]]), active: () => "m.py", post: (m) => posted.push(m) });
    const view = { dispatch() {}, plugin: () => null, state };
    symbols.setEnabled(true, view);
    assert.equal(symbols.goToDefinition(view), true);
    assert.deepEqual(posted, [{ type: "definition", path: "m.py", line: 1, column: 4, length: 1, name: "f", from: { path: "m.py", line: 4, column: 4, name: "f" } }]);
  });

  it("counts again after a pause when another file changes", () => {
    let scheduled = null;
    const symbols = new ProjectSymbols({ docs: () => new Map(), active: () => "a.py", post: () => {} });
    symbols.recount({ plugin: () => ({ schedule: (delay) => (scheduled = delay) }) });
    assert.equal(scheduled, RECOUNT_DELAY_MS);
  });
});

describe("symbols: what a reader found wrong", () => {
  it("a bare name in Python or JavaScript means the module's, never a method of the class around it", () => {
    const py = "def validate(x):\n    return x\n\nclass A:\n    def validate(self):\n        return validate(1)\n";
    const found = index({ "a.py": py }).definitions("a.py", py.lastIndexOf("validate(1)") + 1);
    assert.deepEqual(found.targets.map((t) => `${t.kind} ${t.container}`), ["function null"]);
    const js = "function save(x) { return x; }\nclass A {\n  save() { return save(1); }\n}\n";
    const jsFound = index({ "a.js": js }).definitions("a.js", js.lastIndexOf("save(1)") + 1);
    assert.deepEqual(jsFound.targets.map((t) => `${t.kind} ${t.container}`), ["function null"]);
    const self = "class A:\n    def run(self):\n        return self.validate()\n\n    def validate(self):\n        return 1\n";
    const member = index({ "b.py": self }).definitions("b.py", self.indexOf("validate()") + 1);
    assert.deepEqual(member.targets.map((t) => `${t.container}.${t.name}`), ["A.validate"]);
  });

  it("a module from outside the project goes nowhere, not to a project name like it", () => {
    const files = {
      "app/io.py": "def load(path):\n    return path\n",
      "app/use.py": "from json import load\nimport os\n\nx = load('a')\ny = os.load()\n",
      "src/http.js": "function get() {}\nmodule.exports = { get };\n",
      "src/use.js": "import { get } from 'axios';\nconst http = require('axios');\nget();\nhttp.get();\n",
    };
    const symbols = index(files);
    const use = files["app/use.py"];
    assert.deepEqual(symbols.definitions("app/use.py", use.indexOf("load('a')") + 1).targets, []);
    assert.deepEqual(symbols.definitions("app/use.py", use.indexOf("load()") + 1).targets, []);
    const js = files["src/use.js"];
    assert.deepEqual(symbols.definitions("src/use.js", js.indexOf("get();") + 1).targets, []);
    assert.deepEqual(symbols.definitions("src/use.js", js.indexOf("get();", js.indexOf("http.")) + 1).targets, []);
  });

  it("an import's own name, an object's key and another function's local are no uses; a top-level arrow function is counted", () => {
    const files = {
      "src/a.js": "export function name() {}\nexport const make = () => 1;\n",
      "src/b.js": "import { name as label } from './a';\nconst o = { name: 1 };\nfunction f() { const name = 2; return name; }\nlabel();\n",
    };
    const symbols = index(files);
    assert.equal(symbols.counts().get("name") ?? 0, 0);
    assert.deepEqual(symbols.usages("src/a.js", files["src/a.js"].indexOf("name")).hits, []);
    assert.deepEqual(symbols.counted("src/a.js").map((d) => `${d.kind} ${d.name}`), ["function name", "function make"]);
  });

  it("a place whose name has moved is found again, nearest first", () => {
    const doc = Text.of(["x = 1", "", "def save():", "    pass", "save()"]);
    const at = (line, column, length) => ({ anchor: doc.line(line).from + column, head: doc.line(line).from + column + length });
    assert.deepEqual(matchRange(doc, 3, 4, 4, "save"), at(3, 4, 4));
    assert.deepEqual(matchRange(doc, 1, 0, 4, "save"), at(3, 4, 4));
    assert.deepEqual(matchRange(doc, 5, 0, 0, "save"), at(5, 0, 0));
    assert.deepEqual(matchRange(doc, 2, 0, 3, "gone"), at(2, 0, 0));
  });
});
