"""Runs solutions through the Mac app's own test harnesses (mac/Sources/OpenGrindRunner/Resources/Harness),
so CI judges code exactly the way the app will: same argument decoding (strings, nested lists, trees,
linked lists, classes), same in-place rule, same returned-value encoding.

The harness protocol is `<command> spec.json results.jsonl START`: one JSON record per line, a "start"
record before each test and a "case" record after it. Like the app, a test that runs past its deadline
is killed and the harness is relaunched from the next test.
"""
import base64, hashlib, json, os, platform, re, shutil, subprocess, sys, tempfile, time, zlib
from pathlib import Path

HARNESS = Path(__file__).resolve().parents[2] / "mac/Sources/OpenGrindRunner/Resources/Harness"
PY = sys.executable
JAVA_HOME = Path(os.environ["JAVA_HOME"]) if "JAVA_HOME" in os.environ else next(
    (Path(d) for d in ("/opt/homebrew/opt/openjdk",) if Path(d, "bin/javac").exists()),
    Path(shutil.which("javac") or "/usr/bin/javac").resolve().parents[1])
STACK_KB = 65532  # what the app gives the main thread (macOS's hard limit); Node's own limit sits 6 MB below
JAVA_IMPORTS = "import java.util.*; import java.util.function.*; import java.util.stream.*; import java.math.*; "
STARTUP_S = {"python": 3, "javascript": 3, "java": 6, "cpp": 2}
# What the app lets a run's process hold before it stops it: LocalCodeRunner's memoryLimitMB and each language adapter's
# runtimeOverheadMB (mac/Sources/OpenGrindRunner/LanguageAdapters.swift). Keep them in step.
APP_LIMIT_MB = 512
PYTHON_ADDRESS_KB = 4 * 1024 * 1024
APP_MEMORY_MB = {"python": APP_LIMIT_MB + 64, "javascript": APP_LIMIT_MB + 160, "java": APP_LIMIT_MB + 512, "cpp": APP_LIMIT_MB + 32}
# Runs the harness as its one child and writes that child's peak resident memory, in bytes, to argv[1].
_MEASURE = ("import resource, subprocess, sys\n"
            "code = subprocess.call(sys.argv[2:])\n"
            "peak = resource.getrusage(resource.RUSAGE_CHILDREN).ru_maxrss\n"
            "open(sys.argv[1], 'w').write(str(peak if sys.platform == 'darwin' else peak * 1024))\n"
            "sys.exit(code)\n")

camel = lambda s: re.sub(r"_([a-z])", lambda m: m.group(1).upper(), s)


def runner_type(t):
    """Catalog type → the harness type grammar (`list<T>`, `ListNode`, `TreeNode`)."""
    t = t.strip()
    if t.startswith("tree<"):
        return "TreeNode"
    if t.startswith("linked<"):
        return "ListNode"
    if t.startswith("grid<"):
        return f"list<list<{runner_type(t[5:-1])}>>"
    if t.startswith("list<"):
        return f"list<{runner_type(t[5:-1])}>"
    return t


# Kinds built into every harness beyond numbers, strings, lists, trees and linked lists.
# C++ gets each one's definitions from opengrind_kinds.hpp behind OPENGRIND_KIND_<NAME>; Java from the files
# in Harness/kinds/<name>/.
KINDS = ("graph", "narytree", "randomlist", "nexttree", "multilevel", "dlist", "treelist", "quadtree", "nested", "employee",
         "mountain", "master", "formula", "iterator", "matrix", "pages", "reader", "sea", "gridmaster", "robot",
         "badversion", "guessgame", "rand7", "read4", "readbuf")
CPP_KIND_TYPES = {"graph": "Node*", "narytree": "Node*", "randomlist": "Node*", "nexttree": "Node*", "multilevel": "Node*",
                  "dlist": "Node*", "treelist": "Node*",
                  "quadtree": "Node*", "nested": "NestedInteger", "employee": "Employee*", "mountain": "MountainArray",
                  "master": "Master", "formula": "CustomFunction", "iterator": "Iterator", "matrix": "BinaryMatrix",
                  "pages": "HtmlParser", "reader": "ArrayReader", "sea": "Sea", "gridmaster": "GridMaster", "robot": "Robot"}


def kinds_in(rsig):
    """The kinds a runner signature uses, in KINDS order."""
    if rsig["kind"] == "function":
        types = [p["type"] for p in rsig["function"]["params"]] + [rsig["function"]["returns"]]
    else:
        d = rsig["design"]
        types = [p["type"] for p in d["constructor"]] + [t for m in d["methods"] for t in [m["returns"], *(p["type"] for p in m["params"])]]
    used = {re.sub(r"^(list<)+|>+$", "", t) for t in types}
    return [k for k in KINDS if k in used]


def runner_signature(sig):
    def params(ps):
        out = []
        for p in ps:
            q = {"name": p["name"], "type": runner_type(p["type"])}
            q.update({k: p[k] for k in ("passed", "maxCalls") if k in p})
            out.append(q)
        return out
    if sig["kind"] == "class":
        return {"kind": "design", "design": {"className": sig["name"], "constructor": params(sig.get("constructor", [])),
                "methods": [{"name": m["name"], "params": params(m.get("params", [])), "returns": runner_type(m["returns"])} for m in sig["methods"]]}}
    mutated = next((i for i, p in enumerate(sig["params"]) if p.get("mutated")), None)
    f = {"name": sig["name"], "params": params(sig["params"]), "returns": runner_type(sig.get("returns", "void"))}
    if mutated is not None:
        f["inPlaceArgument"] = mutated
    f.update({k: sig[k] for k in ("returnsNode", "returnsCopy") if sig.get(k)})
    return {"kind": "function", "function": f}


def positional(sig, args):
    if sig["kind"] == "class":
        return [args["calls"], args["inputs"]]
    return [args[p["name"]] for p in sig["params"]]


# ---------------------------------------------------------------------------------------------- languages

def _cpp_flags():
    flags = ["-std=c++17", "-O2"]
    if platform.system() == "Darwin":
        sdk = subprocess.run(["xcrun", "--show-sdk-path"], capture_output=True, text=True).stdout.strip()
        if sdk:
            flags += ["-isysroot", sdk]
    elif platform.system() == "Linux":
        flags += ["-stdlib=libc++"]  # the app builds against libc++, and opengrind_hardening.hpp includes its headers
    # The app's CppAdapter.flags: EXTENSIVE, with opengrind_hardening.hpp making its failed checks print (runner.md, C++).
    return flags + ["-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE", "-fsanitize=undefined", "-fno-sanitize-recover=all",
                    "-Werror=return-type", "-fno-color-diagnostics", "-ferror-limit=10"]


_CPP = {}


def _cpp_runtime():
    """The runtime compiled once per process (it takes seconds), with exactly the flags solutions use."""
    if "obj" not in _CPP:
        d = Path(tempfile.mkdtemp(prefix="opengrind-cpp-"))
        for f in ("opengrind_runtime.hpp", "opengrind_hardening.hpp", "opengrind_runtime.cpp"):
            shutil.copy(HARNESS / f, d / f)
        flags = _cpp_flags()
        (d / "probe.cpp").write_text("int main() { return 0; }\n")
        if subprocess.run(["clang++", *flags, "-o", "probe", "probe.cpp"], cwd=d, capture_output=True).returncode:
            flags = [f for f in flags if "sanitize" not in f]  # a clang without the UBSan runtime: judge without it
        p = subprocess.run(["clang++", *flags, "-c", "-o", "runtime.o", "opengrind_runtime.cpp"], cwd=d, capture_output=True, text=True)
        if p.returncode:
            raise RuntimeError("C++ runtime failed to compile: " + p.stderr[-800:])
        _CPP.update(obj=str(d / "runtime.o"), hpp=str(d / "opengrind_runtime.hpp"), flags=flags)
    return _CPP


def _cpp_main(sig):
    kinds = kinds_in(sig)
    out = "".join(f"#define OPENGRIND_KIND_{k.upper()}\n" for k in kinds) + ('#include "opengrind_kinds.hpp"\n' if kinds else "")
    out += '#include "solution.cpp"\n\n'
    if sig["kind"] == "function":
        f = sig["function"]
        out += ("static opengrind::Json opengrind_case(const opengrind::Json& args) {\n    Solution solution;\n"
                f"    return opengrind::invoke(solution, &Solution::{camel(f['name'])}, args, {f.get('inPlaceArgument', -1)});\n}}\n\n")
    else:
        d = sig["design"]
        cls = d["className"]
        value = lambda t: {"int": "int", "long": "long long", "double": "double", "bool": "bool", "string": "string", "char": "char",
                           "ListNode": "ListNode*", "TreeNode": "TreeNode*", **CPP_KIND_TYPES}.get(t) or f"vector<{value(t[5:-1])}>"
        passed = [p for p in d["constructor"] if p.get("passed", True)]  # the runtime strips the others first
        locs = "".join(f"        {value(p['type'])} a{i} = opengrind::Conv<{value(p['type'])}>::from(args[{i}]);\n" for i, p in enumerate(passed))
        ctor = ", ".join(f"a{i}" for i in range(len(passed)))
        table = "".join(f'        {{"{m["name"]}", []({cls}& self, const opengrind::Json& args) {{ return opengrind::invoke(self, &{cls}::{camel(m["name"])}, args, -1); }}}},\n'
                        for m in d["methods"])
        out += (f"static opengrind::Json opengrind_case(const opengrind::Json& test) {{\n    opengrind::Factory<{cls}> make = [](const opengrind::Json& args) {{\n"
                f"        opengrind::expect_arity(args, {len(passed)});\n{locs}        return opengrind::timed([&] {{ return std::make_unique<{cls}>({ctor}); }});\n"
                f"    }};\n    opengrind::MethodTable<{cls}> methods = {{\n{table}    }};\n    return opengrind::run_design<{cls}>(test, make, methods);\n}}\n\n")
    return out + "int main(int argc, char** argv) { return opengrind::run_main(argc, argv, opengrind_case); }\n"


def _declares_class(name, code):
    depth, top = 0, []
    for ch in re.sub(r'//[^\n]*|/\*.*?\*/|"(?:\\.|[^"\\])*"', " ", code, flags=re.S):
        if ch == "{":
            depth += 1
        elif ch == "}":
            depth = max(0, depth - 1)
        elif depth == 0:
            top.append(ch)
    return re.search(rf"\bclass\s+{name}\b", "".join(top)) is not None


# ---------------------------------------------------------------------------------------------- projects

_SEGMENT = re.compile(r"[A-Za-z0-9_][A-Za-z0-9_.-]{0,63}\Z")
_EXTENSIONS = {"python": (".py",), "javascript": (".js",), "java": (".java",), "cpp": (".cpp", ".hpp", ".h")}
_RESERVED_NAMES = {"spec.json", "results.jsonl", "compile.log", "case_out.txt", "classes"}
_RESERVED_STARTS = ("stdout-", "stderr-", "ubsan.")
_RESERVED_BY_LANGUAGE = {"python": {"harness.py"}, "javascript": {"harness.js"}, "java": {"opengrindharness.java"},
                         "cpp": {"main.cpp", "opengrind_runtime.cpp", "opengrind_runtime.hpp", "opengrind_hardening.hpp", "opengrind_kinds.hpp"}}
_STDLIB = {name.casefold() for name in sys.stdlib_module_names}
_JAVA_PACKAGE = re.compile(r"^\s*package\s+[\w.]+\s*;", re.M)
_JAVA_NOISE = re.compile(r'//[^\n]*|/\*.*?\*/|"(?:\\.|[^"\\])*"', re.S)
MAX_FILES, MAX_FILE_BYTES, MAX_PROJECT_BYTES, MAX_CPP_FILES, MAX_DEPTH = 20, 256 * 1024, 1024 * 1024, 8, 4


def entry_file(lang, sig):
    """The file the harness loads, for a runner signature: the same names the app's adapters use."""
    if lang == "java":
        return "Solution.java" if sig["kind"] == "function" else f"{sig['design']['className']}.java"
    return {"python": "solution.py", "javascript": "solution.js", "cpp": "solution.cpp"}[lang]


def project_problem(lang, files, entry):
    """The first thing wrong with a project ({relative path: text}, entry included), in plain words, or None.
    The Python twin of the app's project rules: reference solutions obey the rules a candidate's project does."""
    if len(files) > MAX_FILES:
        return f"a project has at most {MAX_FILES} files"
    if entry not in files:
        return f"the entry file {entry} is missing"
    folded, total = {}, 0
    for path, text in files.items():
        segments = path.split("/")
        limit = 1 if lang == "java" else MAX_DEPTH
        if len(segments) > limit:
            return f"{path}: Java files sit directly in the folder" if lang == "java" else f"{path}: more than {limit} levels of folders and file"
        if not all(_SEGMENT.match(s) for s in segments):
            return f"{path}: a name is letters, digits, _ . and -, and starts with a letter, digit or _"
        if not path.endswith(_EXTENSIONS[lang]):
            return f"{path}: not a {lang} file"
        if lang == "python" and not all((s[:-3] if i == len(segments) - 1 else s).isidentifier() for i, s in enumerate(segments)):
            return f"{path}: a Python file or folder name must be importable"
        folded[path.casefold()] = path
        try:
            size = len(text.encode("utf-8"))
        except UnicodeEncodeError:
            return f"{path}: not valid UTF-8"
        if "\0" in text:
            return f"{path}: holds a NUL character"
        if size > MAX_FILE_BYTES:
            return f"{path}: larger than {MAX_FILE_BYTES // 1024} KB"
        total += size
    if total > MAX_PROJECT_BYTES:
        return f"a project is at most {MAX_PROJECT_BYTES // (1024 * 1024)} MB"
    if len(folded) != len(files):
        return "two files differ only in capital letters"
    spelled = {}
    for path in sorted(files):
        parts = path.split("/")
        for i in range(1, len(parts)):
            folder = "/".join(parts[:i])
            if spelled.setdefault(folder.casefold(), folder) != folder:
                return f"{path}: the folder {spelled[folder.casefold()]} already exists with other capitals"
    for key, path in folded.items():
        parts = key.split("/")
        clash = next(("/".join(parts[:i]) for i in range(1, len(parts)) if "/".join(parts[:i]) in folded), None)
        if clash:
            return f"{path}: {folded[clash]} is a file, so it cannot also be a folder"
        if path != entry and parts[-1] == entry.casefold():
            return f"{path}: only the entry file may be called {entry}"
        first = parts[0]
        if first in _RESERVED_NAMES or first.startswith(_RESERVED_STARTS) or first in _RESERVED_BY_LANGUAGE[lang]:
            return f"{path}: the name {first} is used by the runner"
        if lang == "python" and (first[:-3] if len(parts) == 1 else first) in _STDLIB:
            return f"{path}: would replace the standard library module of that name"
    if lang == "cpp" and sum(p.endswith(".cpp") for p in files) > MAX_CPP_FILES:
        return f"a project has at most {MAX_CPP_FILES} .cpp files"
    if lang == "java":
        for path, text in files.items():
            if _JAVA_PACKAGE.search(_JAVA_NOISE.sub(" ", text)):
                return f"{path}: Java files must not declare a package"
            if _declares_class("OpenGrindHarness", text):
                return f"{path}: the class name OpenGrindHarness is used by the runner"
    return None


def _write_files(ws, files, prefix=""):
    for path, text in files.items():
        target = ws / path
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(prefix + text)


def prepare(lang, code, sig, ws, files=None):
    """Writes the workspace and compiles if needed. Returns the command (without protocol arguments) or raises.
    `files` ({relative path: text}) are the project's files besides the entry, which is `code`."""
    ws = Path(ws)
    files = files or {}
    if files:
        problem = project_problem(lang, {entry_file(lang, sig): code, **files}, entry_file(lang, sig))
        if problem:
            raise RuntimeError(problem)
    if lang == "python":
        _write_files(ws, files)
        (ws / "solution.py").write_text(code)
        shutil.copy(HARNESS / "harness.py", ws / "harness.py")
        return [PY, "-B", "harness.py"]
    if lang == "javascript":
        _write_files(ws, files)
        (ws / "solution.js").write_text(code)
        shutil.copy(HARNESS / "harness.js", ws / "harness.js")
        # The app's heap cap, not a roomier one: V8 sizes its next collection from the cap.
        return ["node", f"--stack-size={STACK_KB - 6 * 1024}", f"--max-old-space-size={APP_LIMIT_MB}", "harness.js"]
    if lang == "java":
        _write_files(ws, files, JAVA_IMPORTS)
        (ws / entry_file(lang, sig)).write_text(JAVA_IMPORTS + code)
        shutil.copy(HARNESS / "OpenGrindHarness.java", ws / "OpenGrindHarness.java")
        sources = [code, *files.values()]
        for node in ("ListNode", "TreeNode"):
            if not any(_declares_class(node, s) for s in sources):
                shutil.copy(HARNESS / f"{node}.java", ws / f"{node}.java")
        for kind in kinds_in(sig):
            for f in sorted((HARNESS / "kinds" / kind).glob("*.java")):
                if not any(_declares_class(f.stem, s) for s in sources):
                    shutil.copy(f, ws / f.name)
        p = subprocess.run([str(JAVA_HOME / "bin/javac"), "-encoding", "UTF-8", "-nowarn", "-Xlint:none", "-d", "classes",
                            *sorted(f.name for f in ws.glob("*.java"))], cwd=ws, capture_output=True, text=True)
        if p.returncode:
            raise RuntimeError("javac: " + p.stderr[-1200:])
        return [str(JAVA_HOME / "bin/java"), "-XX:+UseSerialGC", "-Xmx1024m", "-cp", "classes", "OpenGrindHarness"]
    if lang == "cpp":
        rt = _cpp_runtime()
        _write_files(ws, files)
        (ws / "solution.cpp").write_text(code)
        (ws / "main.cpp").write_text(_cpp_main(sig))
        if kinds_in(sig):
            shutil.copy(HARNESS / "opengrind_kinds.hpp", ws / "opengrind_kinds.hpp")
        # A header can be included by its project path from any folder. -iquote, because plain -I would let a project's math.h replace the C one.
        project = ["-iquote", "."] if files else []
        p = subprocess.run(["clang++", *rt["flags"], *project, "-include", rt["hpp"], "-o", "solution", "main.cpp",
                            *sorted(f for f in files if f.endswith(".cpp")), rt["obj"]], cwd=ws, capture_output=True, text=True)
        if p.returncode:
            raise RuntimeError("clang++: " + p.stderr[-1500:])
        return [str(ws / "solution")]
    raise ValueError(lang)


def run(lang, code, sig, tests, per_test_s, total_s=600, files=None, stack_mb=None, memory=None):
    """Runs `code` on `tests` ({"id", "args"} dicts). Returns {id: {"value": v, "ms": m} | {"error": e, "kind": k}}.
    `files` ({relative path: text}) are the project's other files, for a solution in several files.
    `stack_mb` gives the Java harness a smaller worker stack than its 64 MB (a Codebase phase's stackMb).
    `memory`, a dict, gets "mb": the harness process's peak resident memory over the whole run (the compiler's not counted).

    A test still running `per_test_s` after it started is killed and recorded as {"error": "slow", ...};
    the harness then restarts at the next test. A compile or load failure fails every test with that message.
    """
    # A machine slower than the one the limits were set on (OPENGRIND_VERIFY_SLOWER, e.g. 3) gets that much longer before a test
    # counts as slow, and reports each run time divided by it ("ms"), so every timing check compares like with like. Default 1.
    # "rawMs" is the time as measured, for a check that a version is too slow: on a slower machine it is only slower.
    slower = max(1.0, float(os.environ.get("OPENGRIND_VERIFY_SLOWER") or 1))
    per_test_s, total_s = per_test_s * slower, total_s * slower
    rsig = runner_signature(sig)
    ws = Path(tempfile.mkdtemp(prefix=f"opengrind-{lang}-"))
    try:
        try:
            cmd = prepare(lang, code, rsig, ws, files)
        except Exception as e:  # noqa: BLE001 - a compile error is a result
            return {t["id"]: {"error": str(e)[:1500], "kind": "compile"} for t in tests}
        entry = rsig["function"]["name"] if sig["kind"] == "function" else rsig["design"]["className"]
        method_names = {} if sig["kind"] == "function" else {m["name"]: (m["name"] if lang == "python" else camel(m["name"])) for m in sig["methods"]}
        spec = {"signature": rsig, "entry": entry if lang == "python" or sig["kind"] == "class" else camel(entry), "methodNames": method_names,
                "sourceFile": entry_file(lang, rsig), "tests": [positional(sig, t["args"]) for t in tests], "outputLimit": 8192}
        if files:
            spec["files"] = [entry_file(lang, rsig), *sorted(files)]
        if stack_mb is not None:
            spec["stackMb"] = stack_mb
        (ws / "spec.json").write_text(json.dumps(spec))
        results = ws / "results.jsonl"
        results.touch()
        out, nxt, deadline_total = {}, 0, time.monotonic() + total_s
        env = {**os.environ, "PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8", "PYTHONHASHSEED": "0",
               "NODE_DISABLE_COLORS": "1", "UBSAN_OPTIONS": f"print_stacktrace=0:log_path={ws / 'ubsan'}", "JAVA_HOME": str(JAVA_HOME)}
        while nxt < len(tests):
            pos = results.stat().st_size
            measure = [sys.executable, "-c", _MEASURE, str(ws / "peak")] if memory is not None else []
            # Python has no heap cap of its own: a loop that fills a list without end would take the whole machine's memory before its
            # time is up. (Linux only: macOS has no such limit.)
            cap = f"ulimit -v {PYTHON_ADDRESS_KB} 2>/dev/null; " if lang == "python" else ""
            proc = subprocess.Popen(["/bin/sh", "-c", f'ulimit -s {STACK_KB} 2>/dev/null; {cap}exec "$@"', "sh", *measure, *cmd, "spec.json", "results.jsonl", str(nxt)],
                                    cwd=ws, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE, text=True, start_new_session=memory is not None)
            current, deadline, fatal, done, buf, killed = None, time.monotonic() + per_test_s + STARTUP_S[lang], None, False, "", False
            while True:
                exited = proc.poll() is not None  # checked before reading, so nothing written before exit is missed
                with open(results, encoding="utf-8", errors="replace") as fh:
                    fh.seek(pos)
                    chunk = fh.read()
                    pos = fh.tell()
                buf += chunk
                while "\n" in buf:
                    line, buf = buf.split("\n", 1)
                    try:
                        rec = json.loads(line)
                    except json.JSONDecodeError:
                        continue
                    ev = rec.get("event")
                    if ev == "start":
                        current, deadline = rec["index"], time.monotonic() + per_test_s
                    elif ev == "case":
                        i = rec["index"]
                        out[tests[i]["id"]] = ({"value": rec.get("actual"), "ms": round(rec.get("ms", 0) / slower, 1), "rawMs": rec.get("ms", 0)} if rec.get("ok")
                                               else {"error": rec.get("error") or "failed", "kind": rec.get("kind", "exception")})
                        current, nxt, deadline = None, i + 1, time.monotonic() + per_test_s
                    elif ev == "fatal":
                        fatal = rec
                    elif ev == "done":
                        done = True
                if done or fatal or exited:
                    if not exited:
                        proc.wait(timeout=10)
                    break
                if time.monotonic() > deadline or time.monotonic() > deadline_total:
                    if memory is not None:
                        os.killpg(proc.pid, 9)  # the measuring parent and the harness under it
                    else:
                        proc.kill()
                    proc.wait()
                    killed = True
                    if current is not None:
                        out[tests[current]["id"]] = {"error": "slow", "ms": round(per_test_s * 1000), "kind": "timeout"}
                        nxt = current + 1
                    else:
                        for t in tests[nxt:]:
                            out[t["id"]] = {"error": "the harness didn't start in time", "kind": "internal"}
                        nxt = len(tests)
                    break
                time.sleep(0.02)
            if time.monotonic() > deadline_total:
                for t in tests[nxt:]:
                    out.setdefault(t["id"], {"error": "slow", "ms": 0, "kind": "timeout"})
                break
            if fatal and fatal.get("kind") in ("compile", "load"):
                for t in tests[nxt:]:
                    out[t["id"]] = {"error": fatal.get("message", "")[:1500], "kind": fatal["kind"]}
                break
            # A test we killed for time is already recorded as slow; only a process that died by itself crashed.
            if not done and not killed and nxt < len(tests) and tests[nxt]["id"] not in out:
                # The process died inside a test (stack overflow, abort, sanitizer): that test failed.
                i = current if current is not None else nxt
                err = (fatal or {}).get("message") or (proc.stderr.read() if proc.stderr else "") or "crashed"
                log = "".join(p.read_text(errors="replace") for p in ws.glob("ubsan.*"))
                out[tests[i]["id"]] = {"error": (log or err)[-600:], "kind": "crash"}
                nxt = i + 1
            if memory is not None and (ws / "peak").exists():
                memory["mb"] = max(memory.get("mb", 0), int((ws / "peak").read_text() or 0) >> 20)
            if done:
                break
        for t in tests:
            out.setdefault(t["id"], {"error": "not run", "kind": "internal"})
        return out
    finally:
        shutil.rmtree(ws, ignore_errors=True)


# ---------------------------------------------------------------------------------------------- comparing

def canonical(v):
    """Compact JSON with sorted keys; a whole double is written as an integer and any other double
    with 12 significant digits (%.12g). Comparator.swift writes exactly the same text."""
    if v is None:
        return "null"
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, int):
        return str(v)
    if isinstance(v, float):
        return str(int(v)) if v.is_integer() and abs(v) < 2 ** 53 else "%.12g" % v
    if isinstance(v, str):
        return json.dumps(v, ensure_ascii=False)
    if isinstance(v, list):
        return "[" + ",".join(canonical(x) for x in v) + "]"
    if isinstance(v, dict):
        return "{" + ",".join(json.dumps(k, ensure_ascii=False) + ":" + canonical(v[k]) for k in sorted(v)) + "}"
    raise TypeError(type(v))


def _arranged(v, mode):
    if mode in ("unordered", "unordered-nested") and isinstance(v, list):
        items = [sorted(x, key=canonical) if mode == "unordered-nested" and isinstance(x, list) else x for x in v]
        return sorted(items, key=canonical)
    return v


def fingerprint(v, mode):
    """A large expected value stored as its hash: the app hashes the returned value the same way (Comparator.swift)."""
    text = canonical(_arranged(v, mode)).encode()
    return {"sha256": hashlib.sha256(text).hexdigest(), "bytes": len(text)}


def pack(v):
    """A long answer that can't be hashed (float mode), stored compressed: raw DEFLATE of its JSON,
    in base64. The app unpacks it when it loads the question (CatalogQuestion.swift)."""
    text = json.dumps(v, separators=(",", ":"), ensure_ascii=False).encode()
    c = zlib.compressobj(9, zlib.DEFLATED, -15)
    return {"deflate": base64.b64encode(c.compress(text) + c.flush()).decode(), "bytes": len(text)}


def is_packed(v):
    return isinstance(v, dict) and set(v) == {"deflate", "bytes"}


def unpack(v):
    return json.loads(zlib.decompress(base64.b64decode(v["deflate"]), -15)) if is_packed(v) else v


def is_fingerprint(v):
    return isinstance(v, dict) and set(v) == {"sha256", "bytes"}


def can_fingerprint(v, mode):
    """Not in float mode: a tolerance can't survive hashing. Exact mode already compares doubles to
    1e-9 relative, which 12 significant digits keep."""
    return mode in ("exact", "unordered", "unordered-nested")


def _equal(a, b, tol):
    if isinstance(a, bool) or isinstance(b, bool):
        return a is b if isinstance(a, bool) and isinstance(b, bool) else False
    if isinstance(a, (int, float)) and isinstance(b, (int, float)):
        if isinstance(a, int) and isinstance(b, int) and tol is None:
            return a == b
        if tol is not None:
            return abs(a - b) <= tol
        return a == b or abs(a - b) <= 1e-9 * max(1, abs(a), abs(b))
    if isinstance(a, list) and isinstance(b, list):
        return len(a) == len(b) and all(_equal(x, y, tol) for x, y in zip(a, b))
    return a == b


def matches(expected, actual, compare, args=None, checker=None):
    """The app's Comparator: exact (doubles to 1e-9 relative), float, unordered, unordered-nested, checker."""
    mode = (compare or {}).get("mode", "exact")
    expected = unpack(expected)
    if is_fingerprint(expected):
        return can_fingerprint(actual, mode) and fingerprint(actual, mode) == expected
    if mode == "float":
        return _equal(expected, actual, compare.get("tolerance", 1e-6))
    if mode in ("unordered", "unordered-nested"):
        if not (isinstance(expected, list) and isinstance(actual, list) and len(expected) == len(actual)):
            return _equal(expected, actual, None)
        return all(_equal(x, y, None) for x, y in zip(_arranged(expected, mode), _arranged(actual, mode)))
    if mode == "checker":
        return bool(checker(args, expected, actual))
    return _equal(expected, actual, None)
