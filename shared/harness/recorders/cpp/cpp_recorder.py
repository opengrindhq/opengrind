"""The C++ step recorder: runs C++ code on one input under lldb and writes what each line did, as recorder.py writes
it for Python (formats/trace.schema.json). Code writes it, never a model. The Mac app's TraceRecorder runs it.

    python3 cpp_recorder.py SPEC OUT

It runs on the developer tools' own Python 3 with PYTHONPATH set to `lldb -P`: the lldb module loads only into the Python it was
built for. SPEC is JSON:

    {"build": {"clang": PATH, "flags": [...], "pch": PATH, "object": PATH, "runtime": "Apple clang 21.0.0"},
     "records": [{"dir": PATH, "harness": "spec-0.json", "source": "...", "signature": {...}, "args": [...],
                  "solution": "yours", "test": "example-1", "stops": false, "limits": {...}, "cut": false}]}

Each record's dir holds main.cpp and solution.cpp as the runner writes them, and the harness's spec of that one test (harness).
Records in one dir share one build. pch and object are the runtime built with these flags; without them the runtime is compiled
from source (runtimeDir). OUT is one answer per record, as recorder.py's: {"trace", "actual"} or {"refused": {"code", "why"}}.

How it works. The code is compiled as the runner compiles it (the same harness, hardening and UBSan) with -O0 -g, and clang's
own syntax tree gives each function's loops, the names a line assigns and the roles. lldb then runs the harness on the test with
breakpoints in the learner's functions: at the start of every line (the first address of each run of a line in the line table,
after the body's opening brace), at the closing brace's cleanup, at each epilogue, and where a C++ exception is thrown. A line's
breakpoint is a line event, and a new frame address a call. At the closing brace the call's variables are read before their
destructors run; the epilogue is the return, and a step out of it gives the returned value (an object of more than 16 bytes is
read where the caller asked for it, kept as the call began). A throw marks the line it left; a signal or a bad access stops the
run on the learner's line. Values are read through lldb's own formatters for libc++ (vector, deque, string, map, set, the
unordered ones, stack, queue, priority_queue, pair, tuple), and plain values in bulk from memory. Each stop costs lldb about
3.5 ms, so a long run is refused as too slow before it is too long. A class question's run is its whole test: each call the
test makes of the class (its constructor and methods, not its destructor) is a call at the bottom of the stack.

C++ differs from Python in a few places, and the trace follows C++:
- A variable is shown once its declaration has run, and stays until its call ends, like a Python local: leaving a block is no
  del. A lambda that spans lines is a call named after the variable that holds it; its reference captures are shared names. A
  lambda on one line is no call: its work is written on the line that ran it, as a Python lambda's is.
- `this` is a variable only of a method whose class has fields.
- A container held by value is an object at its address, so a vector that moves to a new buffer gives its inner vectors new ids.
- A char is a one-letter text, as the harness encodes it; a pair or a tuple is a list; a pointer to a struct is that object.
- A loop written on one line is one frame: lldb stops where a line starts, and a pass jumps back into the middle of it.

OPENGRIND_RECORDER_DEBUG=1 writes the time of each phase to stderr.
"""
import ctypes
import json
import os
import re
import signal
import struct
import subprocess
import sys
import threading
import time
import traceback
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parents[1]))   # recorder.py, the Python recorder, is two folders up: its words and limits are ours
import recorder as py  # noqa: E402

LIMITS = dict(py.LIMITS)
SOURCE = "solution.cpp"
KEY_ORDER = py.KEY_ORDER
Refusal, Cut = py.Refusal, py.Cut


DEBUG = bool(os.environ.get("OPENGRIND_RECORDER_DEBUG"))
T0 = time.monotonic()


def say(what):
    if DEBUG:
        sys.stderr.write(f"{time.monotonic() - T0:7.3f} {what}\n")


class Fault(Exception):
    """A fault of this recorder: the record is refused, and the others still run."""


# ---------------------------------------------------------------- building

def build(spec_build, dirs):
    """Compiles each folder's main.cpp (with solution.cpp in it) and dumps its syntax tree, all at once. Returns {dir: None | why}."""
    clang, flags = spec_build["clang"], list(spec_build["flags"])
    pch, obj = spec_build.get("pch"), spec_build.get("object")
    runtime_dir = spec_build.get("runtimeDir")
    started = {}
    for d in dirs:
        d = Path(d)
        head = ["-include-pch", pch] if pch else ["-include", str(Path(runtime_dir) / "opengrind_runtime.hpp")]
        log = open(d / "compile.log", "wb")
        ast = open(d / "ast.json", "wb")
        jobs = [subprocess.Popen([clang, *flags, *head, "-c", "-o", "main.o", "main.cpp"], cwd=d, stdout=log, stderr=subprocess.STDOUT),
                subprocess.Popen([clang, *flags, *head, "-fsyntax-only", "-Xclang", "-ast-dump=json", "main.cpp"], cwd=d, stdout=ast,
                                 stderr=subprocess.DEVNULL)]
        if not obj:
            jobs.append(subprocess.Popen([clang, *flags, "-c", "-o", "runtime.o", str(Path(runtime_dir) / "opengrind_runtime.cpp")],
                                         cwd=d, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL))
        started[str(d)] = (jobs, log, ast)
    out = {}
    for d, (jobs, log, ast) in started.items():
        codes = [j.wait() for j in jobs]
        log.close()
        ast.close()
        if codes[0] != 0:
            out[d] = "the code does not compile: " + compile_error((Path(d) / "compile.log").read_text(errors="replace"))
            continue
        if any(codes[1:]):
            out[d] = "fault: the syntax tree or the runtime did not build"
            continue
        link = subprocess.run([clang, *flags, "-o", "solution", "main.o", obj or "runtime.o"], cwd=d, capture_output=True, text=True)
        out[d] = None if link.returncode == 0 else "the code does not link: " + compile_error(link.stdout + link.stderr)
        if link.returncode == 0:
            out[d] = sign(d)
        if out[d] is None:
            # macOS checks a new program the first time it starts (about 0.3 s): started here with no test, it exits at once,
            # and the check is done while lldb reads the build.
            subprocess.Popen([str(Path(d) / "solution")], cwd=d, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL,
                             stderr=subprocess.DEVNULL)
    return out


ENTITLEMENTS = """<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict><key>com.apple.security.get-task-allow</key><true/></dict></plist>
"""


def sign(d):
    """Signs the build ad hoc with get-task-allow, as Xcode signs a debug build: a program that allows it may be controlled
    by debugserver without the system's authorization for task ports, which can ask for an administrator's password."""
    plist = Path(d) / "debuggee.entitlements"
    plist.write_text(ENTITLEMENTS)
    done = subprocess.run(["/usr/bin/codesign", "-s", "-", "-f", "--entitlements", str(plist), "solution"], cwd=d,
                          capture_output=True, text=True)
    return None if done.returncode == 0 else "fault: the build could not be signed: " + (done.stderr.strip() or "codesign failed")[:200]


def compile_error(text):
    """The first error, as `line N: message`, without a path."""
    for line in text.splitlines():
        m = re.match(r"^(?:\./)?([^:\s]+):(\d+):\d+: (?:fatal )?error: (.*)$", line)
        if m:
            where = f"line {m.group(2)}: " if m.group(1) == SOURCE else ""
            return (where + m.group(3))[:200]
    for line in text.splitlines():
        if "error" in line:
            return py.PATH.sub("a file", line.strip())[:200]
    return "clang failed"


# ---------------------------------------------------------------- what the code says (clang's syntax tree)

WRAPS = {"ImplicitCastExpr", "ParenExpr", "MaterializeTemporaryExpr", "CXXBindTemporaryExpr", "ExprWithCleanups",
         "ConstantExpr", "FullExpr", "CXXFunctionalCastExpr"}
# Itanium names a class's constructor and destructor more than once: C1, D1 and D0 call C2 or D2, which hold the body, and
# share its lines, so a one-line body would be entered twice.
THUNK = re.compile(r"(C1|D1|D0)E")
FUNCTIONS = {"FunctionDecl", "CXXMethodDecl", "CXXConstructorDecl", "CXXDestructorDecl", "CXXConversionDecl"}
LOOPS = {"ForStmt", "WhileStmt", "DoStmt", "CXXForRangeStmt"}
ASSIGNS = {"operator=", "operator+=", "operator-=", "operator*=", "operator/=", "operator%=", "operator|=", "operator&=",
           "operator^=", "operator<<=", "operator>>="}
TAKES = {"top", "front", "back"}
PUTS = {"push", "push_back", "push_front", "emplace", "emplace_back", "emplace_front", "insert"}


class Where:
    """The syntax tree writes a location's file and line only when they change: this follows them in the order they are written."""

    def __init__(self):
        self.file, self.line = None, None

    def read(self, loc):
        if not isinstance(loc, dict) or not loc:
            return None
        if "spellingLoc" in loc or "expansionLoc" in loc:
            got = None
            for key, part in loc.items():
                if key in ("spellingLoc", "expansionLoc"):
                    r = self.read(part)
                    if key == "expansionLoc":
                        got = r
            return got
        if "file" in loc:
            self.file = loc["file"]
        if "line" in loc:
            self.line = loc["line"]
        if "offset" not in loc:
            return None
        return (os.path.basename(self.file or ""), self.line, loc.get("col", 0))

    def walk(self, node):
        if isinstance(node, list):
            for x in node:
                self.walk(x)
            return
        if not isinstance(node, dict):
            return
        for key, value in list(node.items()):
            if key == "loc":
                node["_loc"] = self.read(value)
            elif key == "range":
                node["_b"] = self.read(value.get("begin", {}))
                node["_e"] = self.read(value.get("end", {}))
            elif key in ("inner", "array_filler") or isinstance(value, (dict, list)) and key not in ("includedFrom", "type"):
                self.walk(value)


def kids(n):
    return [c for c in n.get("inner", []) if isinstance(c, dict)]


def strip(n):
    while n and n.get("kind") in WRAPS and kids(n):
        n = kids(n)[0]
    return n


def ref(n):
    """The variable an expression is, when it is a bare name."""
    n = strip(n)
    if n and n.get("kind") == "DeclRefExpr":
        d = n.get("referencedDecl", {})
        if d.get("kind") in ("VarDecl", "ParmVarDecl", "BindingDecl"):
            return d.get("name")
    return None


def line_of(n, end=False):
    at = n.get("_e" if end else "_b") or n.get("_loc")
    return at[1] if at else None


def mine(n):
    at = n.get("_b") or n.get("_loc")
    return bool(at) and at[0] == SOURCE


def subscript(n):
    """(base, index) of L[i], built in or an operator[]."""
    n = strip(n)
    if not n:
        return None
    k = kids(n)
    if n.get("kind") == "ArraySubscriptExpr" and len(k) == 2:
        return k[0], k[1]
    if n.get("kind") == "CXXOperatorCallExpr" and len(k) == 3 and callee(n) == "operator[]":
        return k[1], k[2]
    return None


def callee(n):
    k = kids(n)
    if not k:
        return None
    c = strip(k[0])
    return (c.get("referencedDecl") or {}).get("name") if c and c.get("kind") == "DeclRefExpr" else None


def member_call(n):
    """(object, method, args) of S.m(args) with S a bare name."""
    n = strip(n)
    if not n or n.get("kind") != "CXXMemberCallExpr":
        return None
    k = kids(n)
    if not k or k[0].get("kind") != "MemberExpr" or not kids(k[0]):
        return None
    return ref(kids(k[0])[0]), k[0].get("name"), k[1:]


def pair_refs(n):
    """(a, b) when an expression is a pair of bare names: {a, b}, make_pair(a, b), pair(a, b)."""
    n = strip(n)
    if not n:
        return None
    k = kids(n)
    if n.get("kind") == "CXXConstructExpr" and len(k) == 1:
        return pair_refs(k[0])
    if n.get("kind") in ("InitListExpr", "CXXConstructExpr", "CXXTemporaryObjectExpr") and len(k) == 2:
        names = (ref(k[0]), ref(k[1]))
        return names if all(names) else None
    if n.get("kind") == "CallExpr" and len(k) == 3 and "make_pair" in (strip(k[0]).get("referencedDecl") or {}).get("name", ""):
        names = (ref(k[1]), ref(k[2]))
        return names if all(names) else None
    return None


class Unit:
    """One function or lambda of the solution's file: its name, lines, loops, the names each line assigns, its roles."""

    def __init__(self, kind, name, node, body, klass=None):
        self.kind, self.name, self.klass = kind, name, klass
        self.first, self.last = line_of(body), line_of(body, end=True)
        self.open = (body.get("_b") or (None, self.first, 0))[1:]   # where the body's { is: (line, column)
        self.begin = line_of(node)
        self.inline = kind == "lambda" and self.first == self.last
        self.empty = not kids(body)   # `{}`: its one place to stop is the closing brace, where it already returns
        nodes = []
        stack = [body]
        while stack:
            n = stack.pop()
            nodes.append(n)
            for c in kids(n):
                if c.get("kind") not in ("LambdaExpr", "CXXRecordDecl"):
                    stack.append(c)
        nodes = [n for n in nodes if n.get("_b") or n.get("_loc")]
        nodes.sort(key=lambda n: (n.get("_b") or n["_loc"])[1:])
        self.loops, self.stores = [], {}
        for n in nodes:
            k = n.get("kind")
            if k in LOOPS:
                parts = kids(n)
                if not parts:
                    continue
                inner = n.get("inner", [])
                loop_body = inner[0] if k == "DoStmt" else inner[-1]
                head = line_of(inner[-1]) if k == "DoStmt" else line_of(n)
                stmts = kids(loop_body) if loop_body.get("kind") == "CompoundStmt" and kids(loop_body) else [loop_body]
                b0 = line_of(stmts[0]) or line_of(loop_body)
                b1 = max((line_of(s, end=True) or 0) for s in stmts) or line_of(loop_body, end=True)
                if head and b0 and b1:
                    self.loops.append((head, b0, b1))
                if k == "CXXForRangeStmt" and len(inner) >= 2:
                    for name in declared(inner[-2]):
                        self.stores.setdefault(head, []).append((name, True))
            elif k in ("BinaryOperator", "CompoundAssignOperator") and (n.get("opcode", "").endswith("=") and n.get("opcode") not in ("==", "!=", "<=", ">=")):
                lhs = kids(n)[0] if kids(n) else None
                name = ref(lhs) if lhs else None
                if name:
                    self.stores.setdefault(line_of(lhs), []).append((name, False))
            elif k == "CXXOperatorCallExpr" and callee(n) in ASSIGNS and len(kids(n)) >= 2:
                name = ref(kids(n)[1])
                if name:
                    self.stores.setdefault(line_of(kids(n)[1]), []).append((name, False))
            elif k == "VarDecl" and kids(n) and n.get("name") and n.get("init"):
                self.stores.setdefault(line_of(n), []).append((n["name"], False))
        self.roles = roles_of(nodes)


def declared(decl_stmt):
    """The names a declaration statement declares, a structured binding's included."""
    out = []
    for d in kids(decl_stmt):
        if d.get("kind") == "VarDecl" and d.get("name"):
            out.append(d["name"])
        elif d.get("kind") == "DecompositionDecl":
            out += [b["name"] for b in kids(d) if b.get("kind") == "BindingDecl" and b.get("name")]
    return out


def roles_of(nodes):
    """formats/trace.schema.json roles, of one function's own body, read as recorder.py reads Python's (roles_of)."""
    inner = set()
    for n in nodes:
        s = subscript(n)
        if s and subscript(s[0]):
            inner.add(id(strip(s[0])))
    index, cell, positions = {}, [], {}

    def add(table, key, value):
        if key and value and key != value and value not in table.setdefault(key, []):
            table[key].append(value)

    def item_source(e):
        s = subscript(e)
        if s:
            return ref(s[0])
        m = member_call(e)
        if m and m[1] in TAKES and m[0]:
            return m[0]
        return None

    bound, pair_bound, put, put_pair = {}, {}, {}, {}
    for n in nodes:
        k = n.get("kind")
        s = subscript(n)
        if s and id(strip(n)) not in inner and ref(s[0]) and ref(s[1]):
            add(index, ref(s[1]), ref(s[0]))
        if k == "ForStmt":
            inner_parts = n.get("inner", [])
            cond = strip(inner_parts[2]) if len(inner_parts) == 5 else None
            if cond and cond.get("kind") == "BinaryOperator" and cond.get("opcode") in ("<", "<=", "!=") and len(kids(cond)) == 2:
                v, size = ref(kids(cond)[0]), member_call(kids(cond)[1])
                if v and size and size[1] in ("size", "length") and size[0]:
                    add(index, v, size[0])
        if k == "CXXForRangeStmt":
            inner_parts = n.get("inner", [])
            over = strip(kids(inner_parts[1])[0]) if len(inner_parts) >= 8 and kids(inner_parts[1]) else None
            over_ref = None
            if over and over.get("kind") == "VarDecl" and kids(over):
                over_ref = ref(kids(over)[0])
            if over_ref:
                names = declared(inner_parts[-2])
                if len(names) == 1:
                    bound[names[0]] = over_ref
                elif len(names) == 2:
                    pair_bound[tuple(names)] = over_ref
        if k == "VarDecl" and kids(n) and n.get("init"):
            src = item_source(kids(n)[0])
            if src:
                bound[n["name"]] = src
        if k == "DecompositionDecl" and kids(n):
            names = [b["name"] for b in kids(n) if b.get("kind") == "BindingDecl"]
            src = item_source(kids(n)[0])
            if src and len(names) == 2:
                pair_bound[tuple(names)] = src
        if k == "BinaryOperator" and n.get("opcode") == "=" and len(kids(n)) == 2:
            lhs, rhs = kids(n)
            if ref(lhs) and item_source(rhs):
                bound[ref(lhs)] = item_source(rhs)
            s2 = subscript(lhs)
            if s2 and ref(s2[0]) and ref(s2[1]):
                put.setdefault(ref(s2[0]), set()).add(ref(s2[1]))
        m = member_call(n)
        if m and m[0] and m[1] in PUTS and m[2]:
            if len(m[2]) == 2 and m[1].startswith("emplace") and ref(m[2][0]) and ref(m[2][1]):
                put_pair.setdefault(m[0], set()).add((ref(m[2][0]), ref(m[2][1])))
            elif ref(m[2][0]):
                put.setdefault(m[0], set()).add(ref(m[2][0]))
            elif pair_refs(m[2][0]):
                put_pair.setdefault(m[0], set()).add(pair_refs(m[2][0]))
    for n in nodes:
        s = subscript(n)
        if not s:
            continue
        base, e = s
        outer = subscript(base)
        if ref(base):
            lst = ref(base)
            src = item_source(e)
            if src:
                add(positions, src, lst)
            if ref(e):
                for src, names in put.items():
                    if ref(e) in names:
                        add(positions, src, lst)
                if ref(e) in bound:
                    add(positions, bound[ref(e)], lst)
        elif outer and ref(outer[0]):
            lst, a, b = ref(outer[0]), ref(outer[1]), ref(e)
            if a and b:
                if [a, b, lst] not in cell:
                    cell.append([a, b, lst])
                for src, pairs in put_pair.items():
                    if (a, b) in pairs:
                        add(positions, src, lst)
                if (a, b) in pair_bound:
                    add(positions, pair_bound[(a, b)], lst)
                elif a in bound and b in bound and bound[a] == bound[b]:
                    add(positions, bound[a], lst)
    out = {}
    if index:
        out["index"] = {k: v[:16] for k, v in list(index.items())[:16]}
    if cell:
        out["cell"] = cell[:16]
    if positions:
        out["positions"] = {k: v[:16] for k, v in list(positions.items())[:16]}
    return out


def analyse(ast_path):
    """The functions and lambdas of the solution's file."""
    tree = json.loads(Path(ast_path).read_text(encoding="utf-8", errors="replace"))
    Where().walk(tree)
    units, lambda_bodies = [], set()
    stack = [(tree, [], None)]
    while stack:
        n, up, klass = stack.pop()
        k = n.get("kind")
        if k in ("CXXRecordDecl", "ClassTemplateSpecializationDecl") and n.get("name"):
            klass = n["name"]
        if k == "LambdaExpr" and mine(n):
            body = next((c for c in reversed(kids(n)) if c.get("kind") == "CompoundStmt"), None)
            if body:
                units.append(Unit("lambda", lambda_name(up), n, body))
                lambda_bodies.add((line_of(body), line_of(body, end=True)))
        elif k in FUNCTIONS and mine(n) and n.get("name"):
            body = next((c for c in kids(n) if c.get("kind") == "CompoundStmt"), None)
            if body:
                units.append(Unit("function", n["name"], n, body, klass))
        for c in kids(n):
            stack.append((c, up + [n], klass))
    seen, out = set(), []
    for u in units:
        if u.kind == "function" and (u.first, u.last) in lambda_bodies:
            continue   # a lambda's operator() is the lambda
        key = (u.kind, u.first, u.last)
        if key not in seen:
            seen.add(key)
            out.append(u)
    return out


def lambda_name(up):
    """The variable a lambda is put in: `auto dfs = [&](...) {...}`, `function<int(int)> go = ...`, `dfs = ...`."""
    for n in reversed(up):
        k = n.get("kind")
        if k in WRAPS or k == "CXXConstructExpr":
            continue
        if k == "VarDecl" and n.get("name"):
            return n["name"]
        if k == "BinaryOperator" and n.get("opcode") == "=":
            return ref(kids(n)[0]) or "lambda"
        if k == "CXXOperatorCallExpr" and callee(n) == "operator=" and len(kids(n)) >= 2:
            return ref(kids(n)[1]) or "lambda"
        break
    return "lambda"


# ---------------------------------------------------------------- the debugger

lldb = None


def load_lldb():
    global lldb
    if lldb is None:
        import lldb as module
        lldb = module
    return lldb


class Function:
    """A function of the learner's file as the binary has it."""

    def __init__(self, sb, unit, entry_name, design=False):
        self.sb, self.unit = sb, unit
        self.key = sb.GetStartAddress().GetFileAddress()
        self.name = unit.name
        # A class's run begins at any call of the class the test makes: its constructor or a method, not its destructor, and
        # not one with an empty body, which runs no line of its own (what a constructor made shows in the next call).
        self.is_entry = unit.kind == "function" and (
            unit.klass == entry_name and not unit.name.startswith("~") and not unit.empty if design else unit.name == entry_name)
        self.is_lambda = unit.kind == "lambda"
        self.loops = unit.loops
        self.stores = unit.stores
        self.returns = sb.GetType().GetFunctionReturnType()
        self.void = self.returns.GetName() == "void"
        # An object of more than 16 bytes is returned through memory the caller gives (arm64's x8, x86-64's rdi), which a
        # step out can't find again: it is kept as the call starts. Smaller ones come back in registers.
        returned = self.returns.GetCanonicalType()
        self.indirect = returned.GetTypeClass() in (lldb.eTypeClassClass, lldb.eTypeClassStruct, lldb.eTypeClassUnion) \
            and returned.GetByteSize() > 16


class Session:
    """One build: its target, its learner functions and their breakpoints, launched once for each record of the folder."""

    def __init__(self, debugger, folder, entry_name, design=False):
        self.dir = Path(folder)
        self.design = design
        self.source = (self.dir / SOURCE).read_text(encoding="utf-8", errors="replace").split("\n")
        self.units = analyse(self.dir / "ast.json")
        self.target = debugger.CreateTarget(str(self.dir / "solution"))
        if not self.target.IsValid():
            raise Fault("lldb could not load the build")
        self.functions = {}   # function start (file address) -> Function
        self.at = {}          # breakpoint address (file address) -> [(kind, Function, line)]
        self.entry_name = entry_name
        self.arch = self.target.GetTriple() or ""
        self._find()

    def code_line(self, line):
        """Whether a line holds code of its own: not only braces, else and the like."""
        if not 0 < line <= len(self.source):
            return False
        text = re.sub(r"//.*|/\*.*?\*/", "", self.source[line - 1])
        return re.sub(r"\belse\b|\bdo\b|[{}();,\s]", "", text) != ""

    def unit_for(self, sb, lines):
        lam = "lambda" in (sb.GetName() or "") or "$_" in (sb.GetName() or "")
        first = min(lines)
        best = None
        for u in self.units:
            if (u.kind == "lambda") != lam or not (u.begin or u.first) <= first <= (u.last or 0):
                continue
            if best is None or (u.last - (u.begin or u.first)) < (best.last - (best.begin or best.first)):
                best = u
        return best

    def _find(self):
        target = self.target
        module = target.GetModuleAtIndex(0)
        by_function = {}
        for ci in range(module.GetNumCompileUnits()):
            cu = module.GetCompileUnitAtIndex(ci)
            if cu.GetFileSpec().GetFilename() != "main.cpp":
                continue   # the runtime's own unit
            spec = next((cu.GetSupportFileAtIndex(i) for i in range(cu.GetNumSupportFiles())
                         if cu.GetSupportFileAtIndex(i).GetFilename() == SOURCE), None)
            if spec is None:
                continue
            for line in range(1, len(self.source) + 1):
                li = cu.FindLineEntryIndex(0, line, spec, True)
                while li != 0xFFFFFFFF:
                    le = cu.GetLineEntryAtIndex(li)
                    addr = le.GetStartAddress()
                    sb = addr.GetFunction()
                    if sb.IsValid():
                        key = sb.GetStartAddress().GetFileAddress()
                        by_function.setdefault(key, (sb, []))[1].append((addr.GetFileAddress(), line, le.GetColumn()))
                    li = cu.FindLineEntryIndex(li + 1, line, spec, True)
        for key, (sb, entries) in by_function.items():
            name = sb.GetName() or ""
            if name.startswith("__cxx_global") or name.startswith("_GLOBAL__"):
                continue
            unit = self.unit_for(sb, [line for _, line, _ in entries])
            if unit is None or unit.inline:
                continue
            if THUNK.search(sb.GetMangledName() or "") and (unit.name == unit.klass or unit.name.startswith("~")):
                continue   # a complete or deleting constructor or destructor: it calls the base one, which holds the body
            fn = Function(sb, unit, self.entry_name, self.design)
            self.functions[key] = fn
            start = sb.GetStartAddress().GetFileAddress()
            body = start + sb.GetPrologueByteSize()
            # The closing brace's line holds the cleanup every return goes through (destructors run there at -O0): a call's
            # variables are read there, while they are whole, when that line holds nothing else.
            closing = unit.last if unit.last != unit.first and not self.code_line(unit.last) else None
            started = False
            last_line = None
            for addr, line, col in sorted(entries):
                # Code before the body's brace (the prologue, the parameters stored) is no line of the code.
                if addr >= body and (line, col) > unit.open and (line != last_line or not started):
                    if self.code_line(line):
                        self.at.setdefault(addr, []).append(("line", fn, line))
                    elif line == closing:
                        self.at.setdefault(addr, []).append(("leave", fn, None))
                    started = True
                last_line = line
            for addr in self.epilogues(sb):
                self.at.setdefault(addr, []).append(("exit", fn, None))
            if fn.indirect:
                self.at.setdefault(start, []).append(("start", fn, None))
        for addr in self.at:
            bp = target.BreakpointCreateBySBAddress(target.ResolveFileAddress(addr))
            if not bp.IsValid() or bp.GetNumLocations() == 0:
                raise Fault(f"no breakpoint at {addr:#x}")
        self.throw = target.BreakpointCreateForException(lldb.eLanguageTypeC_plus_plus, False, True)

    def epilogues(self, sb):
        """The first instruction of each epilogue: from there on the frame is taken down, so variables can't be read after it."""
        target = self.target
        ins = sb.GetInstructions(target)
        xs = [ins.GetInstructionAtIndex(i) for i in range(ins.GetSize())]
        out = []
        for i, x in enumerate(xs):
            if not x.GetMnemonic(target).startswith("ret"):
                continue
            j = i
            while j > 0:
                m, o = xs[j - 1].GetMnemonic(target), xs[j - 1].GetOperands(target)
                arm64 = (m == "add" and o.replace(" ", "").startswith("sp,sp")) or (m in ("ldp", "ldr") and "[sp" in o)
                x86 = m in ("pop", "popq", "leave", "leaveq") or (m in ("add", "addq") and "rsp" in o)   # not tried on an Intel Mac
                if arm64 or x86:
                    j -= 1
                else:
                    break
            out.append(xs[j].GetAddress().GetFileAddress())
        return out


# ---------------------------------------------------------------- values

STD = "std::__1::"


def bare(name):
    return name.replace(STD, "std::")


class Plan:
    """How the values of one C++ type are read, and written in the trace. Made once for each type."""
    __slots__ = ("how", "name", "size", "type", "pointee", "inner", "elem", "key", "val", "parts", "fields", "pack", "contiguous",
                 "layout")

    def __init__(self, how, name):
        self.how, self.name = how, name
        self.size, self.type, self.pointee, self.inner = 0, None, None, None
        self.elem, self.key, self.val, self.parts, self.fields, self.pack = None, None, None, None, None, None
        self.contiguous = False
        self.layout = False        # a pair's two parts as (offset, plan), when both are plain values or pairs of them; None if not


SEQS = ("std::vector<", "std::deque<", "std::list<", "std::forward_list<", "std::queue<", "std::multiset<", "std::unordered_multiset<")
ADAPTERS = ("std::stack<", "std::priority_queue<")
SETS = ("std::set<", "std::unordered_set<")
MAPS = ("std::map<", "std::unordered_map<")
CONTAINERS = {"seq", "adapter", "stdarray", "array", "set", "map", "pair", "tuple", "object"}
PACKS = {("int", 1): "b", ("int", 2): "h", ("int", 4): "i", ("int", 8): "q", ("uint", 1): "B", ("uint", 2): "H", ("uint", 4): "I",
         ("uint", 8): "Q", ("bool", 1): "?", ("char", 1): "B", ("float", 4): "f", ("float", 8): "d"}


def ktext(key):
    """A key as one text, to compare keys by: the same for the same key."""
    if type(key) is int:
        return str(key)
    if type(key) is list and all(type(x) is int for x in key):
        return "[" + ",".join(map(str, key)) + "]"
    return json.dumps(key, separators=(",", ":"))


def scalar(raw, offset, p):
    """A plain value read from a value's bytes."""
    x = struct.unpack_from("<" + p.pack, raw, offset)[0]
    if p.how == "char":
        return chr(x)
    if p.how == "float":
        return Values.number(x)
    return x


class Values:
    """Reads lldb values as the trace writes them, and keeps the ids of the objects it has seen."""

    def __init__(self, run):
        self.run = run
        self.plans = {}      # a type's name as lldb spells it -> Plan
        self.canon = {}      # a canonical type's name -> Plan
        self.ids = {}        # object identity -> id
        self.next_id = 1

    # -- plans
    def plan(self, v):
        name = v.GetTypeName()
        if not name:
            return Plan(None, "an unreadable value")
        p = self.plans.get(name)
        if p is None:
            p = self.plans[name] = self.plan_of(v.GetType())
        return p

    def plan_of(self, t):
        if t.IsReferenceType():
            p = Plan("ref", "")
            p.inner = self.plan_of(t.GetDereferencedType())
            return p
        ct = t.GetCanonicalType()
        cname = ct.GetName()
        p = self.canon.get(cname)
        if p is None:
            p = self.canon[cname] = Plan(None, bare(cname))   # kept first: a node's type holds a pointer to itself
            self._fill(p, ct)
        return p

    def _fill(self, p, t):
        name = p.name
        p.type, p.size = t, t.GetByteSize()
        tc = t.GetTypeClass()
        if tc == lldb.eTypeClassBuiltin:
            b = t.GetBasicType()
            if b == lldb.eBasicTypeBool:
                p.how = "bool"
            elif b in (lldb.eBasicTypeChar, lldb.eBasicTypeSignedChar):
                p.how = "char"
            elif b in (lldb.eBasicTypeFloat, lldb.eBasicTypeDouble):
                p.how = "float"
            elif b in (lldb.eBasicTypeUnsignedChar, lldb.eBasicTypeUnsignedShort, lldb.eBasicTypeUnsignedInt, lldb.eBasicTypeUnsignedLong,
                       lldb.eBasicTypeUnsignedLongLong, lldb.eBasicTypeChar16, lldb.eBasicTypeChar32, lldb.eBasicTypeWChar,
                       lldb.eBasicTypeUnsignedWChar):
                p.how = "uint"
            elif b in (lldb.eBasicTypeShort, lldb.eBasicTypeInt, lldb.eBasicTypeLong, lldb.eBasicTypeLongLong, lldb.eBasicTypeSignedWChar):
                p.how = "int"
        elif tc == lldb.eTypeClassEnumeration:
            p.how = "int"
        elif tc == lldb.eTypeClassPointer:
            pointee = self.plan_of(t.GetPointeeType())
            if pointee.how == "object":
                p.how, p.pointee = "pointer", pointee
        elif tc == lldb.eTypeClassArray:
            p.how, p.contiguous = "array", True
        elif tc in (lldb.eTypeClassClass, lldb.eTypeClassStruct, lldb.eTypeClassUnion):
            if name.startswith("std::basic_string<char,") or name == "std::string":
                p.how = "string"
            elif name.startswith("std::vector<bool,"):
                p.how = "seq"
            elif name.startswith(SEQS):
                p.how, p.contiguous = "seq", name.startswith("std::vector<")
            elif name.startswith(ADAPTERS):
                p.how = "adapter"
            elif name.startswith("std::array<"):
                p.how, p.contiguous = "stdarray", True
            elif name.startswith(SETS):
                p.how = "set"
            elif name.startswith(MAPS):
                p.how = "map"
            elif name.startswith("std::pair<"):
                p.how = "pair"
            elif name.startswith("std::tuple<"):
                p.how = "tuple"
            elif not (name.startswith("std::") or name.startswith("opengrind::") or "lambda" in name or "unnamed" in name or "$_" in name):
                p.how = "object"
        p.pack = PACKS.get((p.how, p.size))

    def supported(self, v):
        """Whether a variable is one the trace holds."""
        p = self.plan(v)
        if p.how == "ref":
            p = p.inner
        return p.how is not None

    def oid(self, identity):
        got = self.ids.get(identity)
        if got is None:
            got = self.ids[identity] = f"o{self.next_id}"
            self.next_id += 1
        return got

    # -- values
    def value(self, v, found, fallback=None, p=None):
        """The trace's value of an lldb value; the objects it points to go into found (id -> (value, plan))."""
        if p is None:
            p = self.plan(v)
        if p.how == "ref":
            v, p = v.Dereference(), p.inner
        how = p.how
        if how == "int":
            return v.GetValueAsSigned()
        if how == "uint":
            return v.GetValueAsUnsigned()
        if how == "bool":
            return v.GetValueAsUnsigned() != 0
        if how == "char":
            return chr(v.GetValueAsUnsigned() & 0xFF)
        if how == "float":
            err = lldb.SBError()
            x = v.GetData().GetFloat(err, 0) if p.size == 4 else v.GetData().GetDouble(err, 0)
            return self.number(x)
        if how == "string":
            return self.text(v)
        if how == "pointer":
            addr = v.GetValueAsUnsigned()
            if addr == 0:
                return None
            if not self.run.readable(addr):
                raise Refusal("unsupported", "a pointer to memory the code does not own")
            o = self.oid((addr, p.pointee.name))
            if o not in found:
                found[o] = (v.Dereference(), p.pointee)
            return {"$": o}
        if how is None:
            raise Refusal("unsupported", f"a value of type {p.name[:60]}")
        addr = v.GetLoadAddress()
        o = self.oid(("at", fallback, p.name) if addr in (lldb.LLDB_INVALID_ADDRESS, 0) and fallback is not None else (addr, p.name))
        if o not in found:
            found[o] = (v, p)
        return {"$": o}

    @staticmethod
    def number(x):
        if x != x:
            raise Refusal("unsupported", "NaN")
        if x in (float("inf"), float("-inf")):
            return {"$": "inf" if x > 0 else "-inf"}
        return x

    def key(self, v, found, fallback=None, p=None):
        if p is None:
            p = self.plan(v)
        if p.how == "ref":
            v, p = v.Dereference(), p.inner
        if p.how == "pair" and self.layout(p) and all(fp.pack for _, fp in p.layout):
            raw = self.raw(v, p.size)
            if raw is not None:
                return self.flat(raw, 0, p)
        if p.how in ("pair", "tuple"):
            parts = self.part_values(v, p, {}, None)
            if len(parts) > 8 or any(isinstance(x, dict) for x in parts):
                raise Refusal("unsupported", "a key that is more than a few plain values")
            return parts
        if p.how in CONTAINERS:
            raise Refusal("unsupported", "a key that is a container")
        return self.value(v, found, fallback, p)

    @staticmethod
    def text(v):
        """A std::string, from lldb's summary of it: the text in quotes, with C's escapes."""
        s = v.GetSummary()
        if s and s.startswith('u8"'):
            s = s[2:]
        if s is None or len(s) < 2 or s[0] != '"' or s[-1] != '"':
            raise Refusal("unsupported", "a text lldb cannot read")
        return unquote(s[1:-1])

    def layout(self, p):
        """A pair's parts, by where they sit in its bytes, when each is a plain value or a pair of them: read in one go."""
        if p.layout is False:
            p.layout = None
            t = p.type
            if p.how == "pair" and t.GetNumberOfDirectBaseClasses() == 0 and t.GetNumberOfFields() == 2:
                parts = []
                for i in range(2):
                    f = t.GetFieldAtIndex(i)
                    fp = self.plan_of(f.GetType())
                    if fp.how == "ref" or not (fp.pack or fp.how == "pair" and self.layout(fp)):
                        return None
                    parts.append((f.GetOffsetInBytes(), fp))
                p.layout = parts
        return p.layout

    def raw(self, v, size):
        err = lldb.SBError()
        data = v.GetData().ReadRawData(err, 0, size)
        return data if err.Success() and data is not None and len(data) == size else None

    def flat(self, raw, offset, p):
        """A pair of plain values as a list, from its bytes."""
        return [scalar(raw, offset + off, fp) if fp.pack else self.flat(raw, offset + off, fp) for off, fp in p.layout]

    def part_values(self, v, p, found, o):
        if self.layout(p):
            raw = self.raw(v, p.size)
            if raw is not None and all(fp.pack for _, fp in p.layout):
                return self.flat(raw, 0, p)
        n = v.GetNumChildren(9)
        if p.parts is None or len(p.parts) != n:
            p.parts = [self.plan(v.GetChildAtIndex(i)) for i in range(n)]
        return [self.value(v.GetChildAtIndex(i), found, (o, i), p.parts[i]) for i in range(n)]

    def children(self, v, p):
        """The container's items as lldb's formatters give them, and how many."""
        if p.how == "adapter":
            v = v.GetChildMemberWithName("c")
        elif p.how == "stdarray":
            v = v.GetChildMemberWithName("__elems_")
        most = self.run.limits["items"]
        n = v.GetNumChildren(most + 1)
        if n > most:
            raise Refusal("too-big", f"a list of more than {most} items")
        self.run.work += 1 + n
        if self.run.work > self.run.limits["work"]:
            raise Refusal("too-slow", "the run is too much to write down")
        return v, n

    def list_values(self, v, p, found, o):
        c, n = self.children(v, p)
        if n == 0:
            return []
        first = c.GetChildAtIndex(0)
        if p.elem is None:
            p.elem = self.plan(first)
        e = p.elem
        if p.contiguous and e.pack and n > 1:
            addr = first.GetLoadAddress()
            data = self.run.read(addr, n * e.size) if addr not in (lldb.LLDB_INVALID_ADDRESS, 0) else None
            if data is not None:
                xs = struct.unpack(f"<{n}{e.pack}", data)
                if e.how == "char":
                    return [chr(x) for x in xs]
                if e.how == "float":
                    return [self.number(x) for x in xs]
                return list(xs)
        return [self.value(c.GetChildAtIndex(i) if i else first, found, (o, i), e) for i in range(n)]

    def field_plans(self, p):
        out = []

        def walk(t):
            t = t.GetCanonicalType()
            for i in range(t.GetNumberOfDirectBaseClasses()):
                walk(t.GetDirectBaseClassAtIndex(i).GetType())
            for i in range(t.GetNumberOfFields()):
                f = t.GetFieldAtIndex(i)
                name = f.GetName()
                if name and not name.startswith("_"):
                    fp = self.plan_of(f.GetType())
                    if (fp.inner if fp.how == "ref" else fp).how is not None:
                        out.append((name, fp))

        walk(p.type)
        return out

    def content(self, o, item, found):
        """An object as the trace writes it in new."""
        v, p = item
        how = p.how
        if how == "object":
            if p.fields is None:
                p.fields = self.field_plans(p)
            if len(p.fields) > 32:
                raise Refusal("too-big", "an object with more than 32 fields")
            self.run.work += 1
            return {"kind": "object", "type": short_type(p.name),
                    "fields": {name: self.value(v.GetChildMemberWithName(name), found, (o, name), fp) for name, fp in p.fields}}
        if how in ("seq", "adapter", "stdarray", "array"):
            return {"kind": "list", "items": self.list_values(v, p, found, o)}
        if how in ("pair", "tuple"):
            return {"kind": "list", "items": self.part_values(v, p, found, o)}
        if how == "set":
            c, n = self.children(v, p)
            now = {}
            for i in range(n):
                x = c.GetChildAtIndex(i)
                if p.elem is None:
                    p.elem = self.plan(x)
                key = self.key(x, found, (o, i), p.elem)
                now[ktext(key)] = key
            return {"kind": "set", "items": self.run.in_order(o, now)}
        if how == "map":
            c, n = self.children(v, p)
            now, values = {}, {}
            entry = None
            for i in range(n):
                x = c.GetChildAtIndex(i)
                if entry is None:
                    entry = self.plan(x)
                # An entry of plain values (a pair of them as its key) is read from its bytes in one go.
                layout = self.layout(entry)
                if layout and layout[1][1].pack and (layout[0][1].pack or all(fp.pack for _, fp in layout[0][1].layout)):
                    raw = self.raw(x, entry.size)
                    if raw is not None:
                        (k_off, kp), (v_off, vp) = layout
                        key = scalar(raw, k_off, kp) if kp.pack else self.flat(raw, k_off, kp)
                        text = ktext(key)
                        now[text] = key
                        values[text] = scalar(raw, v_off, vp)
                        continue
                first, second = x.GetChildAtIndex(0), x.GetChildAtIndex(1)
                if p.key is None:
                    p.key, p.val = self.plan(first), self.plan(second)
                key = self.key(first, found, (o, i, 0), p.key)
                text = ktext(key)
                now[text] = key
                values[text] = self.value(second, found, (o, text), p.val)
            return {"kind": "map", "entries": [[key, values[text]] for text, key in self.run.in_order_pairs(o, now)]}
        raise Refusal("unsupported", f"a value of type {p.name[:60]}")


ESCAPES = {"n": "\n", "t": "\t", "r": "\r", '"': '"', "\\": "\\", "'": "'", "0": "\0", "a": "\a", "b": "\b", "f": "\f",
           "v": "\v", "e": "\x1b"}


def unquote(body):
    """lldb's escaped text back to the text: \\xff is a byte, \\u and \\U a character, and the bytes are read as UTF-8."""
    out, i = bytearray(), 0
    while i < len(body):
        ch = body[i]
        if ch != "\\" or i + 1 >= len(body):
            out += ch.encode("utf-8", "surrogatepass")
            i += 1
            continue
        nx = body[i + 1]
        try:
            if nx == "x":
                out.append(int(body[i + 2:i + 4], 16))
                i += 4
            elif nx in ("u", "U"):
                width = 4 if nx == "u" else 8
                out += chr(int(body[i + 2:i + 2 + width], 16)).encode("utf-8", "surrogatepass")
                i += 2 + width
            else:
                out += ESCAPES.get(nx, nx).encode("utf-8")
                i += 2
        except ValueError:
            out += nx.encode("utf-8")
            i += 2
    return out.decode("utf-8", "replace")


def place(o, key):
    return f"{o}[{json.dumps(key, separators=(',', ':'), ensure_ascii=False)}]"


def diff(o, old, new, sets, dels):
    """What changed in one object, as recorder.py's Recorder.diff writes it, with keys compared by their texts."""
    k = new["kind"]
    if k == "list":
        a, b = old["items"], new["items"]
        if len(b) < len(a):
            dels.append(f"{o}[{len(b)}]")
        for i, x in enumerate(b):
            if i >= len(a) or not py.same(a[i], x):
                sets[f"{o}[{i}]"] = x
    elif k == "set":
        before = {ktext(m) for m in old["items"]}
        now = {ktext(m): m for m in new["items"]}
        for text, m in now.items():
            if text not in before:
                sets[place(o, m)] = True
        dels += [place(o, m) for m in old["items"] if ktext(m) not in now]
    elif k == "map":
        before = {ktext(key): v for key, v in old["entries"]}
        now = set()
        for key, v in new["entries"]:
            text = ktext(key)
            now.add(text)
            if text not in before or not py.same(before[text], v):
                sets[place(o, key)] = v
        dels += [place(o, key) for key, _ in old["entries"] if ktext(key) not in now]
    else:
        for f, v in new["fields"].items():
            if f not in old["fields"] or not py.same(old["fields"][f], v):
                sets[f"{o}.{f}"] = v
        dels += [f"{o}.{f}" for f in old["fields"] if f not in new["fields"]]


def short_type(name):
    depth, cut = 0, []
    for ch in name:
        if ch == "<":
            depth += 1
        elif ch == ">":
            depth -= 1
        elif depth == 0:
            cut.append(ch)
    return "".join(cut).split("::")[-1].replace("struct ", "").replace("class ", "").strip()[:40] or "object"


def words(value, heap, depth=0):
    """formats/figure.json steps.words, of a trace value."""
    if isinstance(value, dict):
        o = value.get("$")
        if o in ("inf", "-inf"):
            return "∞" if o == "inf" else "-∞"
        if depth > 5:
            return "…"
        c = heap.get(o)
        if c is None:
            return "…"
        if c["kind"] == "list":
            return "[" + ", ".join(words(x, heap, depth + 1) for x in c["items"][:64]) + "]"
        if c["kind"] == "set":
            members = sorted(c["items"], key=lambda m: py.sort_key(tuple(m) if isinstance(m, list) else m))
            return "[" + ", ".join(words(x, heap, depth + 1) for x in members[:64]) + "]"
        if c["kind"] == "map":
            return "{" + ", ".join(f"{words(a, heap, depth + 1)}: {words(b, heap, depth + 1)}" for a, b in c["entries"][:64]) + "}"
        return words(c["fields"]["val"], heap, depth + 1) if "val" in c["fields"] else c["type"]
    if isinstance(value, list):
        return "[" + ", ".join(words(x, heap, depth + 1) for x in value[:64]) + "]"
    return py.words(value)


# ---------------------------------------------------------------- the run

class Call:
    def __init__(self, fn, cfa):
        self.fn, self.cfa = fn, cfa
        self.started = False
        self.enter = None
        self.seen = {}             # variable -> its value as last written
        self.last_line = None
        self.last_pc = None
        self.line_frame = None
        self.passes, self.fresh = {}, {}
        self.sret = None
        self.shares = []
        self.leaving = None        # the variables as the call began to leave, before its destructors ran


class Pending:
    def __init__(self, frame, call, stores=(), real=True):
        self.frame, self.call, self.stores, self.real = frame, call, list(stores), real


libproc = None


def footprint(pid):
    """The process's physical footprint in bytes, or 0."""
    global libproc
    try:
        if libproc is None:
            libproc = ctypes.CDLL("/usr/lib/libproc.dylib")
        buf = (ctypes.c_uint64 * 64)()
        if libproc.proc_pid_rusage(pid, 2, ctypes.byref(buf)) != 0:   # RUSAGE_INFO_V2
            return 0
        return buf[9]   # ri_phys_footprint: after the 16-byte uuid, the 7th field
    except Exception:  # noqa: BLE001
        return 0


class Run:
    """One record: the debuggee launched on its test, its stops turned into frames."""

    def __init__(self, session, rec):
        self.s = session
        self.rec = rec
        self.limits = {**LIMITS, **(rec.get("limits") or {})}
        self.cut_ok = bool(rec.get("cut"))
        self.stops = bool(rec.get("stops"))
        self.values = Values(self)
        self.heap = {}
        self.order = {}
        self.frames, self.stack, self.pending = [], [], None
        self.events, self.work = 0, 0
        self.entered = []
        self.raised = None
        self.done = False
        self.cut = False
        # A class's run is the whole test: it is done after the last of the test's calls that run a line of their own, each
        # at the bottom of the stack. A call the code doesn't write, or writes empty, is not waited for.
        self.calls_left = None
        if session.design:
            entries = {fn.name for fn in session.functions.values() if fn.is_entry}
            self.calls_left = sum(1 for i, op in enumerate(rec["args"][0])
                                  if (session.entry_name if i == 0 or op == session.entry_name else camel(op)) in entries)
        self.process = None
        self.started = time.monotonic()
        self.readable_cache = {}
        self.pending_sret = {}     # frame address -> where the call's returned object goes
        self.stop_id, self.stop_frames = None, None

    # -- the debuggee
    def readable(self, addr):
        page = addr >> 12
        got = self.readable_cache.get(page)
        if got is None:
            err = lldb.SBError()
            self.process.ReadMemory(addr, 1, err)
            got = self.readable_cache[page] = err.Success()
        return got

    def read(self, addr, size):
        err = lldb.SBError()
        data = self.process.ReadMemory(addr, size, err)
        return data if err.Success() and data is not None and len(data) == size else None

    def in_order(self, o, now):
        """A set's members, in the order they came: new ones in a sorted order (recorder.py's sort_key)."""
        order = self.order.setdefault(o, {})
        for gone in [m for m in order if m not in now]:
            del order[gone]
        fresh = sorted((m for m in now if m not in order), key=lambda m: py.sort_key(tuple(now[m]) if isinstance(now[m], list) else now[m]))
        for m in fresh:
            order[m] = now[m]
        return list(order.values())

    def in_order_pairs(self, o, now):
        self.in_order(o, now)
        return list(self.order[o].items())

    def check(self):
        self.events += 1
        if time.monotonic() - self.started > self.limits["seconds"]:
            raise Refusal("too-slow", f"longer than {self.limits['seconds']:g} s")
        if self.events % 256 == 0 and footprint(self.process.GetProcessID()) > self.limits["memory_mb"] << 20:
            raise Refusal("too-big", "the run holds too much memory")

    # -- the stack
    def learner_frames(self, th):
        """{cfa: SBFrame} of the learner's calls on the thread's stack, innermost first, and the innermost one's index."""
        stop = self.process.GetStopID()
        if stop == self.stop_id:
            return self.stop_frames
        out, first = {}, None
        n = th.GetNumFrames()
        bottom = self.stack[0].cfa if self.stack else None
        for i in range(n):
            fr = th.GetFrameAtIndex(i)
            key = fr.GetFunction().GetStartAddress().GetFileAddress() if fr.GetFunction().IsValid() else None
            if key in self.s.functions:
                cfa = fr.GetCFA()
                out[cfa] = fr
                if first is None:
                    first = (i, fr, self.s.functions[key])
                if cfa == bottom:
                    break
        self.stop_id, self.stop_frames = stop, (out, first)
        return out, first

    def unwound(self, frames):
        """Calls that left without a return (an exception went through them) are taken off."""
        popped = False
        while self.stack and self.stack[-1].cfa not in frames:
            gone, popped = self.stack.pop(), True
            if self.pending is not None and self.pending.call is gone:
                self.pending = None
        # A class's calls come one after another at the bottom: only an error that took the last call off ends its run.
        if not self.stack and (popped or self.calls_left is None):
            self.done = bool(self.frames)

    # -- values
    def own_vars(self, call, fr, now):
        """The call's variables the trace shows: declared on a line that has run, with a value it can hold."""
        out = {}
        best = {}
        fn = call.fn
        for v in fr.GetVariables(True, True, False, True):
            name = v.GetName()
            if not name or name.startswith("__"):
                continue
            if name == "this":
                if fn.is_lambda:
                    for field in self.captures(v):
                        out.setdefault(field[0], field[1])
                    continue
                if not self.has_fields(v):
                    continue
                out[name] = v
                continue
            # A local is shown once the line declaring it has run: before that its memory holds anything (a block entered
            # again holds what the last pass left, destroyed). Leaving a block is no del: the name keeps its last value.
            decl = v.GetDeclaration().GetLine()
            if not (decl < now or v.GetValueType() == lldb.eValueTypeVariableArgument):
                continue
            if not self.values.supported(v):
                continue
            if name in best and best[name] > decl:
                continue
            best[name] = decl
            out[name] = v
        return out

    def captures(self, closure):
        """A lambda's captures by value, as its own variables; those by reference are shared names (enter.shares)."""
        out = []
        target = closure.Dereference()
        t = target.GetType().GetCanonicalType()
        for i in range(t.GetNumberOfFields()):
            f = t.GetFieldAtIndex(i)
            if f.GetName() and not f.GetType().IsReferenceType() and f.GetName() != "this":
                child = target.GetChildMemberWithName(f.GetName())
                if self.values.supported(child):
                    out.append((f.GetName(), child))
        return out

    def shared(self, call, fr):
        this = fr.FindVariable("this")
        if not this.IsValid():
            return []
        target = this.Dereference()
        t = target.GetType().GetCanonicalType()
        out = []
        for i in range(t.GetNumberOfFields()):
            f = t.GetFieldAtIndex(i)
            if f.GetName() and f.GetType().IsReferenceType() and self.values.supported(target.GetChildMemberWithName(f.GetName())):
                if any(f.GetName() in c.seen for c in self.stack[:-1]):
                    out.append(f.GetName())
        return out

    def has_fields(self, this):
        t = this.GetType().GetPointeeType().GetCanonicalType()
        return t.GetNumberOfFields() > 0 or t.GetNumberOfDirectBaseClasses() > 0

    def snapshot(self, th, roots=(), lines=None):
        """Every started call's variables, and every object they reach, as the trace writes them."""
        found, names = {}, []
        frames, _ = self.learner_frames(th)
        for call in self.stack:
            if not call.started:
                continue
            fr = frames.get(call.cfa)
            if fr is None:
                continue
            now = (lines or {}).get(id(call), call.last_line or 0)
            vals = {n: self.values.value(v, found) for n, v in self.own_vars(call, fr, now).items()}
            names.append((call, vals))
        for r in roots:
            self.values.value(r, found)
        heap, todo = {}, list(found.items())
        while todo:
            o, v = todo.pop(0)
            if o in heap:
                continue
            more = {}
            heap[o] = self.values.content(o, v, more)
            if len(heap) > self.limits["objects"]:
                raise Refusal("too-big", f"more than {self.limits['objects']} objects at once")
            if self.work > self.limits["work"]:
                raise Refusal("too-slow", "the run is too much to write down")
            todo += [(a, b) for a, b in more.items() if a not in heap]
        return names, heap

    # -- frames, as recorder.py's
    def add_frame(self, frame):
        if len(self.frames) >= self.limits["frames"]:
            if self.cut_ok:
                raise Cut()
            raise Refusal("too-long", f"more than {self.limits['frames']} lines")
        self.frames.append(frame)

    def finish(self, th, roots=(), exit_value=None, has_exit=False, loops_ok=False, lines=None, taken=None):
        p = self.pending
        self.pending = None
        names, heap = taken if taken is not None else self.snapshot(th, roots, lines)
        if p is None:
            self.baseline(names, heap)
            return
        fr = p.frame
        new = {o: c for o, c in heap.items() if o not in self.heap}
        if new:
            fr["new"] = {**fr.get("new", {}), **new}
        sets, dels = {}, []
        for call, now in names:
            for n, v in now.items():
                if n not in call.seen or not py.same(call.seen[n], v):
                    sets[n] = v
        for o, c in heap.items():
            if o in self.heap and o not in new:
                diff(o, self.heap[o], c, sets, dels)
        for name, is_loop in p.stores:
            if is_loop and not loops_ok:
                continue
            for call, now in reversed(names):
                if name in now and (call is p.call or name in p.call.shares):
                    sets.setdefault(name, now[name])
                    break
        if sets:
            fr["set"] = {**fr.get("set", {}), **sets}
        if dels:
            fr["del"] = [*fr.get("del", []), *dels]
        if has_exit:
            fr["exit"] = exit_value
        self.baseline(names, heap)
        if p.real or any(k in fr for k in ("new", "set", "del", "exit", "loop", "error")):
            self.add_frame(fr)

    def baseline(self, names, heap):
        for call, now in names:
            call.seen.update(now)
        self.heap.update(heap)

    # -- the events
    def on_line(self, th, fn, line, pc):
        fr = th.GetFrameAtIndex(0)
        cfa = fr.GetCFA()
        frames, _ = self.learner_frames(th)
        self.unwound(frames)
        call = self.stack[-1] if self.stack else None
        if call is None or call.cfa != cfa or call.fn is not fn:
            if not self.stack and not fn.is_entry:
                return   # code of the file that runs before the function the test calls
            if self.done:
                return
            if len(self.stack) >= self.limits["depth"]:
                raise Refusal("too-deep", f"more than {self.limits['depth']} calls on the stack")
            self.check()
            self.finish(th)
            call = Call(fn, cfa)
            call.sret = self.pending_sret.pop(cfa, None)
            self.stack.append(call)
            if fn.name not in self.entered:
                self.entered.append(fn.name)
        self.check()
        if call.line_frame is not None and call.last_line == line and call.last_pc is not None and pc > call.last_pc \
                and self.pending is not None and self.pending.call is call:
            call.last_pc = pc
            return   # the same line, carried on after a jump within it
        first = not call.started
        prev, passed = call.line_frame, False
        for i, (head, b0, b1) in enumerate(fn.loops):
            if line == head:
                call.fresh[i] = not (call.last_line is not None and b0 <= call.last_line <= b1)
            if prev is not None and prev["line"] == head and line != head and b0 <= line <= b1:
                n = 0 if call.fresh.get(i, True) else call.passes.get(i, -1) + 1
                call.fresh[i], call.passes[i], passed = False, n, True
                prev["loop"] = n
                if i:
                    prev["of"] = i
        self.finish(th, loops_ok=passed, lines={id(call): line})
        frame = {"line": line}
        call.last_line, call.line_frame, call.last_pc = line, frame, pc
        if first:
            call.started = True
            if fn.is_lambda:
                call.shares = self.shared(call, fr)
            names, heap = self.snapshot(th, lines={id(call): line})
            new = {o: c for o, c in heap.items() if o not in self.heap}
            if new:
                frame["new"] = new
            self.baseline(names, heap)
            call.enter = self.enter_of(call, fr, names)
            frame["enter"] = call.enter
        self.pending = Pending(frame, call, fn.stores.get(line, ()))

    def enter_of(self, call, fr, names):
        own = next((now for c, now in names if c is call), {})
        args = []
        for v in fr.GetVariables(True, False, False, True):
            n = v.GetName()
            if n in own and len(args) < 16:
                args.append([n, own[n]])
        shown = [words(v, self.heap) for n, v in args if n != "this"]
        fn = call.fn
        text = f"{fn.name}({', '.join(shown)})"
        if len(text) > 120:
            text = text[:119] + "…"
        enter = {"fn": fn.name, "text": text, "args": args}
        if call.shares:
            enter["shares"] = call.shares
        return enter

    def on_start(self, th, fn):
        """A function that returns an object by value starts: where the object goes (the indirect result register) is kept."""
        if not self.stack and not fn.is_entry or self.done:
            return
        fr = th.GetFrameAtIndex(0)
        reg = fr.FindRegister("x8") if self.s.arch.startswith("arm64") else fr.FindRegister("rdi")
        if reg.IsValid():
            self.pending_sret[fr.GetCFA()] = reg.GetValueAsUnsigned()

    def on_leave(self, th, fn):
        """The call reaches its closing brace, on its way out: its variables are read now, before its destructors run."""
        fr = th.GetFrameAtIndex(0)
        frames, _ = self.learner_frames(th)
        self.unwound(frames)
        call = self.stack[-1] if self.stack else None
        if call is None or call.cfa != fr.GetCFA() or call.fn is not fn or not call.started:
            return
        call.leaving = self.snapshot(th, lines={id(call): (call.last_line or 0) + 1})

    def on_exit(self, th, fn):
        fr = th.GetFrameAtIndex(0)
        frames, _ = self.learner_frames(th)
        self.unwound(frames)
        call = self.stack[-1] if self.stack else None
        if call is None or call.cfa != fr.GetCFA() or call.fn is not fn or not call.started:
            return
        self.check()
        if self.pending is None or self.pending.call is not call:
            self.pending = Pending({"line": call.last_line}, call, real=False)
        taken = call.leaving or self.snapshot(th, lines={id(call): (call.last_line or 0) + 1})
        th.StepOut()
        out, found = None, {}
        if not fn.void:
            rv = th.GetStopReturnValue()
            if (not rv.IsValid() or rv.GetError().Fail()) and call.sret:
                rv = self.s.target.CreateValueFromAddress("returned", lldb.SBAddress(call.sret, self.s.target), fn.returns)
            if rv.IsValid() and rv.GetError().Success() and self.values.supported(rv):
                out = self.values.value(rv, found)
                names, heap = taken
                todo = [(a, b) for a, b in found.items() if a not in heap]
                while todo:
                    o, v = todo.pop(0)
                    if o in heap:
                        continue
                    more = {}
                    heap[o] = self.values.content(o, v, more)
                    todo += [(a, b) for a, b in more.items() if a not in heap]
        self.finish(th, exit_value=out, has_exit=True, taken=taken)
        self.stack.pop()
        if self.stack:
            caller = self.stack[-1]
            self.pending = Pending({"line": caller.last_line}, caller, real=False)
        else:
            self.call_over()

    def call_over(self):
        """A bottom call is over. A function's run ends with it; a class's goes on to the test's next call, and ends after its
        last."""
        self.pending = None
        if self.calls_left is not None:
            self.calls_left -= 1
            if self.calls_left > 0:
                return
        self.done = True
        self.s.target.DisableAllBreakpoints()

    def on_error(self, th, crashed):
        """An exception is thrown (or the code crashed) on the line of the innermost call: that line becomes a frame, in the
        state it was in, and the error is kept to stand on it. Whether it ends the run is known later: the code may catch it."""
        frames, first = self.learner_frames(th)
        if first is None or not self.stack:
            return
        self.unwound(frames)
        call = self.stack[-1] if self.stack else None
        if call is None or first[1].GetCFA() != call.cfa:
            return
        p = self.pending
        if p is not None and p.call is call:
            p.frame["error"] = ""
            self.finish(th)
            self.raised = p.frame

    # -- the end
    def stopped_at(self, text):
        if not self.stops or self.raised is None or not self.frames or self.frames[-1] is not self.raised:
            return None
        self.raised["error"] = error_text(text)
        return self.raised


def error_text(text):
    message = " ".join(str(text).split("\n")[0].split())
    return py.PATH.sub("a file", message)[:200]


def crash_text(run, th, folder):
    """Class: message for a run that crashed, from UBSan's report, libc++'s abort message or the signal."""
    logs = ""
    for p in sorted(Path(folder).glob("ubsan.*")):
        logs += p.read_text(errors="replace")
    printed = ""
    try:
        printed = (Path(folder) / "case_out.txt").read_text(errors="replace")
    except OSError:
        pass
    m = re.search(r"runtime error: (.+)", logs + "\n" + printed)
    if m:
        return "Runtime error: " + m.group(1).strip()
    m = re.search(r"libc\+\+ Hardening assertion .*? failed: (.+)", printed + "\n" + logs)
    if m:
        return "Runtime error: " + m.group(1).strip()
    m = re.search(r"terminating due to (uncaught exception of type .+)", printed)
    if m:
        return "Runtime error: " + m.group(1).strip()
    desc = th.GetStopDescription(256) or ""
    if "EXC_BAD_ACCESS" in desc or "SIGSEGV" in desc or "SIGBUS" in desc:
        a = re.search(r"address=(0x[0-9a-f]+)", desc)
        if a and int(a.group(1), 16) < 0x10000:
            return "Segmentation fault: a null pointer was dereferenced"
        return "Segmentation fault: invalid memory access (a dangling pointer, or an index out of bounds)"
    if "SIGFPE" in desc or "EXC_ARITHMETIC" in desc:
        return "Floating-point exception: integer division by zero"
    if "SIGABRT" in desc:
        return "Aborted"
    return "Crashed: " + (desc.split("\n")[0] or "the program stopped")


# ---------------------------------------------------------------- one record

def record(debugger, sessions, built, rec):
    """One record in, one answer out."""
    started = time.monotonic()
    try:
        kind, f = py.reading(rec)
        design = kind == "design"
        args = rec["args"]
        if isinstance(args, dict):
            args = [args["calls"], args["inputs"]] if design else [args[p["name"]] for p in f["params"]]
        rec = {**rec, "args": args}
        if len(json.dumps(args)) > 64 * 1024:
            raise Refusal("too-big", "the input is longer than 64 KB")
        folder = str(Path(rec["dir"]))
        why = built.get(folder)
        if why:
            if why.startswith("fault"):
                raise Fault(why)
            raise Refusal("error", why)
        entry = f["className"] if design else camel(f["name"])
        if folder not in sessions:
            sessions[folder] = Session(debugger, folder, entry, design)
            say("session ready")
        s = sessions[folder]
        if not any(fn.is_entry for fn in s.functions.values()):
            raise Refusal("error", f"{entry} ran no line of its own" if design else f"no method named {entry} in class Solution")
        run = Run(s, rec)
        trace_frames, actual, stopped = drive(run, s, rec)
        trace = {"format": 1, "solution": rec.get("solution", "yours"), "test": rec.get("test", "given"), "language": "cpp",
                 "runtime": rec.get("runtime") or "clang", "entry": entry, "frames": trace_frames}
        roles = {}
        for name in run.entered:
            for u in s.units:
                if u.name == name and u.roles and name not in roles:
                    roles[name] = u.roles
        if roles:
            trace["roles"] = dict(list(roles.items())[:16])
        if run.cut:
            trace["cut"] = True
        elif stopped is None:
            trace["result"] = actual
        return {"trace": trace, "actual": None if stopped is not None else actual, "seconds": round(time.monotonic() - started, 3)}
    except Refusal as r:
        if DEBUG:
            traceback.print_exc()
        return {"refused": {"code": r.code, "why": r.why[:300]}}
    except Fault as e:
        return {"refused": {"code": "fault", "why": str(e)[:300]}}
    except Exception:  # noqa: BLE001 - a fault of the recorder refuses this record, and the others still run
        sys.stderr.write(traceback.format_exc())
        return {"refused": {"code": "fault", "why": traceback.format_exc()[-300:]}}


def camel(name):
    parts = name.split("_")
    return parts[0] + "".join(p[:1].upper() + p[1:] for p in parts[1:])


def drive(run, s, rec):
    """Launches the harness on the record's test and turns its stops into frames. Returns (frames, actual, the error frame)."""
    folder = Path(rec["dir"])
    for p in folder.glob("ubsan.*"):
        p.unlink()
    results = folder / "results.jsonl"
    results.write_text("")
    s.target.EnableAllBreakpoints()
    info = lldb.SBLaunchInfo([rec["harness"], "results.jsonl", "0"])
    info.SetWorkingDirectory(str(folder))
    env = [f"{k}={v}" for k, v in os.environ.items() if k in ("PATH", "HOME", "TMPDIR", "LANG", "LC_ALL")]
    env.append(f"UBSAN_OPTIONS=print_stacktrace=0:dump_registers=0:log_path={folder / 'ubsan'}")
    info.SetEnvironmentEntries(env, False)
    info.AddOpenFileAction(0, "/dev/null", True, False)
    info.AddOpenFileAction(1, str(folder / "stdout.log"), False, True)
    info.AddOpenFileAction(2, str(folder / "stderr.log"), False, True)
    err = lldb.SBError()
    say("launching")
    process = s.target.Launch(info, err)
    if not err.Success() or not process.IsValid():
        raise Fault(f"lldb could not start the program: {err.GetCString()}")
    run.process = process
    say("launched")
    run.started = time.monotonic()
    deadline = run.started + run.limits["seconds"]
    stop = threading.Event()

    def watchdog():
        while not stop.wait(0.05):
            if time.monotonic() > deadline:
                process.SendAsyncInterrupt()
                return

    threading.Thread(target=watchdog, daemon=True).start()
    crashed = None
    try:
        while True:
            state = process.GetState()
            if state != lldb.eStateStopped:
                break
            if time.monotonic() > deadline:
                raise Refusal("too-slow", f"longer than {run.limits['seconds']:g} s")
            th = next((t for t in process if t.GetStopReason() not in (lldb.eStopReasonNone, lldb.eStopReasonInvalid)),
                      process.GetSelectedThread())
            reason = th.GetStopReason()
            if reason == lldb.eStopReasonBreakpoint:
                bid = th.GetStopReasonDataAtIndex(0)
                if bid == s.throw.GetID():
                    run.on_error(th, crashed=False)
                elif not run.done:
                    fr = th.GetFrameAtIndex(0)
                    pc = fr.GetPCAddress().GetFileAddress()
                    for kind, fn, line in s.at.get(pc, ()):
                        if kind == "line":
                            run.on_line(th, fn, line, pc)
                        elif kind == "start":
                            run.on_start(th, fn)
                        elif kind == "leave":
                            run.on_leave(th, fn)
                        elif kind == "exit":
                            run.on_exit(th, fn)
            elif reason in (lldb.eStopReasonSignal, lldb.eStopReasonException):
                sig = th.GetStopReasonDataAtIndex(0) if reason == lldb.eStopReasonSignal else None
                if sig in (signal.SIGSTOP, signal.SIGINT):
                    pass   # the watchdog: the loop's next turn refuses it as too slow
                elif not run.done:
                    run.on_error(th, crashed=True)
                    crashed = crash_text(run, th, folder)
                    break
                else:
                    break
            process.Continue()
    except Cut:
        run.cut = True
    finally:
        say(f"ran: {len(run.frames)} frames, {run.events} events")
        stop.set()
        if process.GetState() not in (lldb.eStateExited, lldb.eStateDetached, lldb.eStateInvalid):
            process.Kill()
    if not run.frames or "enter" not in run.frames[0]:
        if crashed:
            raise Refusal("error", crashed)
        case = harness_case(results)
        if case and not case.get("ok"):
            raise Refusal("error", str(case.get("error", "the code failed"))[:300])
        raise Refusal("error", f"{s.entry_name} ran no line of its own" if s.design else "the function ran no line of its own")
    stopped, actual = None, None
    if crashed:
        stopped = run.stopped_at(crashed)
        if stopped is None:
            raise Refusal("error", crashed)
    elif not run.cut:
        case = harness_case(results)
        if case is None:
            raise Refusal("error", "the program stopped before it answered")
        if case.get("ok"):
            actual = case.get("actual")
        else:
            if case.get("kind") == "internal":
                raise Refusal("error", str(case.get("error"))[:300])
            stopped = run.stopped_at(case.get("error", "error"))
            if stopped is None:
                raise Refusal("error", str(case.get("error"))[:300])
    for frame in run.frames:
        if frame is not stopped:
            frame.pop("error", None)
    return [{k: x[k] for k in KEY_ORDER if k in x} for x in run.frames], actual, stopped


def harness_case(results):
    try:
        lines = results.read_text(encoding="utf-8", errors="replace").splitlines()
    except OSError:
        return None
    for line in lines:
        try:
            r = json.loads(line)
        except ValueError:
            continue
        if r.get("event") == "case":
            return r
    return None


def main():
    say("started")
    spec_path, out_path = sys.argv[1], sys.argv[2]   # read first: lldb's own Python set-up can reset sys.argv
    spec = json.loads(Path(spec_path).read_text(encoding="utf-8"))
    records = spec["records"]
    for r in records:
        r.setdefault("runtime", spec["build"].get("runtime"))
    dirs = sorted({str(Path(r["dir"])) for r in records})
    box = {}

    def building_all():
        try:
            box["built"] = build(spec["build"], dirs)
        except Exception as e:  # noqa: BLE001 - no compiler: every record is refused
            box["built"] = {d: f"fault: the build failed: {e}"[:300] for d in dirs}

    building = threading.Thread(target=building_all)
    building.start()
    load_lldb()   # the debugger is made on the main thread: it sets a signal handler
    say("lldb loaded")
    debugger = lldb.SBDebugger.Create(False)
    debugger.SetAsync(False)
    for setting, value in (("target.max-string-summary-length", "65536"), ("target.max-children-count", "100000")):
        lldb.SBDebugger.SetInternalVariable(setting, value, debugger.GetInstanceName())
    say("debugger made")
    building.join()
    built = box["built"]
    say("built")
    sessions = {}
    answers = [record(debugger, sessions, built, r) for r in records]
    Path(out_path).write_text(json.dumps(answers, ensure_ascii=True, separators=(",", ":")), encoding="utf-8")
    lldb.SBDebugger.Destroy(debugger)
    os._exit(0)   # lldb's own threads can hold a normal exit


if __name__ == "__main__":
    main()
