"""The step recorder: runs Python code on one input and writes what each line did, as a trace
(formats/trace.schema.json). Code writes it, never a model, and the same input gives the same bytes. One file serves the
catalog build (jobs/verify/runs.py) and the Mac app (OpenGrindRunner's TraceRecorder), beside the harness it imports.

    PYTHONHASHSEED=0 python3 recorder.py SPEC OUT

SPEC is JSON: one record, or a list of records. OUT is a record's answer, or a list of answers, one for each:
    {"trace": {...}, "actual": ...}                         the trace, and what the harness encoded the function's answer as
                                                            (null when the run stopped at an error: see "stops")
    {"refused": {"code": CODE, "why": TEXT}}                CODE is unsupported, too-long, too-big, too-slow, too-deep or error
The program exits 0 whatever the answer; it exits non-zero only for a fault of the recorder itself.

A record:
    {"source": "<the solution's code>", "signature": <a harness signature, jobs/verify/runner.py runner_signature>,
     "args": [<one value for each parameter, as the tests store them>], "solution": "monotonic-stack", "test": "example-1",
     "limits": {"frames": 2000, "seconds": 2, "items": 256, "depth": 200}, "cut": false, "stops": false}

For a class (a signature of kind design) args are [calls, inputs], or {"calls", "inputs"}: the run is the whole test, the
constructor and every call it makes, through the harness's own class path. The trace's entry is the class's name and its
result the harness's list of answers, one for each call.

solution defaults to yours (the learner's own code) and test to given. With "stops": true a run that raises is kept: its trace
ends in a frame holding the error (Class: message, one line, no path, at most 200 characters) and has no result. Without it a
run that raises is refused as error.

The solution runs through the Mac app's own harness (decoding of trees and lists, the in-place rule, the answer's encoding), so a
traced run is the judged run. Only the lines of the solution's own file are traced. A frame is one line, and what that line did is
what changed in the solution's variables and in every list, set, map and object they reach, before the next line began; the
syntax of the line adds writes of the value a place already held and the places it read (formats/trace.schema.json, frame).
roles are read from the code, never from values.
"""
import __future__
import ast
import collections
import json
import math
import os
import random
import re
import signal
import sys
import threading
import time
import traceback
import types
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))   # harness.py is beside this file
import harness  # noqa: E402

SOURCE = harness.SOURCE_FILE
# seconds is a backstop for a run that never ends; the work budget (items written down) is what ends a long one the same way every time.
LIMITS = {"frames": 2000, "seconds": 8.0, "items": 256, "depth": 200, "objects": 256, "memory_mb": 1000, "work": 3_000_000}
OWN_MODULES = {"solution", harness.__name__}
# What a harness hands over that has state of its own, or that a candidate cannot see into: not walked.
UNWALKED = {"mountain", "master", "formula", "iterator", "matrix", "pages", "reader", "sea", "gridmaster", "robot", "nested",
            "read4", "readbuf"}
TAKES_OFF = {"pop", "popleft", "popitem"}
PUTS_IN = {"add", "append", "appendleft"}
KEY_ORDER = ("line", "enter", "loop", "of", "new", "set", "del", "read", "exit", "error")


class Refusal(BaseException):
    """Not an Exception, so a solution's own `except Exception` can't swallow it."""

    def __init__(self, code, why):
        super().__init__(f"{code}: {why}")
        self.code, self.why = code, why


class Fault(Refusal):
    """A fault of the recorder, not of the run."""

    def __init__(self, why):
        super().__init__("fault", why)


class Cut(BaseException):
    """The run is longer than the limit and the caller wants what came before it."""


class Unsafe(Exception):
    """A place the recorder will not work out: it would have to run code."""


# ---------------------------------------------------------------- what the code says (roles, loops, lines)

def own(node):
    """The nodes of a function's own body, nested functions and classes left out."""
    stack = list(node.body) if isinstance(node, (ast.FunctionDef, ast.AsyncFunctionDef)) else [node]
    while stack:
        n = stack.pop()
        yield n
        for child in ast.iter_child_nodes(n):
            if not isinstance(child, (ast.FunctionDef, ast.AsyncFunctionDef, ast.ClassDef)):
                stack.append(child)


def at(node):
    return (node.lineno, node.col_offset)


def name_of(node):
    return node.id if isinstance(node, ast.Name) else None


def pair_of(node):
    """(a, b) when the expression is a pair of bare names."""
    if isinstance(node, ast.Tuple) and len(node.elts) == 2 and all(isinstance(e, ast.Name) for e in node.elts):
        return node.elts[0].id, node.elts[1].id
    return None


def item_source(node):
    """S, when this expression is an item of the variable S: S[k], S.pop(), S.popleft(), heappop(S)."""
    if isinstance(node, ast.Subscript) and isinstance(node.value, ast.Name):
        return node.value.id
    if isinstance(node, ast.Call):
        f = node.func
        if isinstance(f, ast.Attribute) and f.attr in TAKES_OFF and isinstance(f.value, ast.Name):
            return f.value.id
        if isinstance(f, ast.Name) and f.id == "heappop" and node.args and isinstance(node.args[0], ast.Name):
            return node.args[0].id
    return None


def roles_of(fn):
    """formats/trace.schema.json roles, of one function's own body."""
    nodes = sorted((n for n in own(fn) if hasattr(n, "lineno")), key=at)
    inner = {id(n.value) for n in nodes if isinstance(n, ast.Subscript)}   # G[r] of G[r][c]: a cell's row, not an index
    index, cell, positions = {}, [], {}

    def add(table, key, value):
        if key != value and value not in table.setdefault(key, []):
            table[key].append(value)

    bound, pair_bound, put, put_pair = {}, {}, {}, {}   # variables holding an item of S, and what the code puts into S
    for n in nodes:
        if isinstance(n, ast.Subscript) and isinstance(n.value, ast.Name) and isinstance(n.slice, ast.Name) and id(n) not in inner:
            add(index, n.slice.id, n.value.id)
        if isinstance(n, ast.For):
            it, t = n.iter, n.target
            if isinstance(t, ast.Tuple) and t.elts and isinstance(t.elts[0], ast.Name) and isinstance(it, ast.Call) \
                    and name_of(it.func) == "enumerate" and it.args and isinstance(it.args[0], ast.Name):
                add(index, t.elts[0].id, it.args[0].id)
            if isinstance(t, ast.Name) and isinstance(it, ast.Call) and name_of(it.func) == "range" and it.args:
                last = it.args[-1] if len(it.args) < 3 else it.args[1]
                if isinstance(last, ast.Call) and name_of(last.func) == "len" and len(last.args) == 1 and isinstance(last.args[0], ast.Name):
                    add(index, t.id, last.args[0].id)
            if isinstance(it, ast.Name):
                if isinstance(t, ast.Name):
                    bound[t.id] = it.id
                elif isinstance(t, ast.Tuple) and pair_of(t):
                    pair_bound[pair_of(t)] = it.id
        if isinstance(n, ast.Assign) and len(n.targets) == 1 and item_source(n.value):
            t, s = n.targets[0], item_source(n.value)
            if isinstance(t, ast.Name):
                bound[t.id] = s
            elif pair_of(t):
                pair_bound[pair_of(t)] = s
        s = a = None
        if isinstance(n, ast.Call) and isinstance(n.func, ast.Attribute) and n.func.attr in PUTS_IN and isinstance(n.func.value, ast.Name) and n.args:
            s, a = n.func.value.id, n.args[0]
        elif isinstance(n, ast.Call) and name_of(n.func) == "heappush" and len(n.args) == 2 and isinstance(n.args[0], ast.Name):
            s, a = n.args[0].id, n.args[1]
        elif isinstance(n, ast.Subscript) and isinstance(n.ctx, ast.Store) and isinstance(n.value, ast.Name):
            s, a = n.value.id, n.slice
        if s is not None:
            if isinstance(a, ast.Name):
                put.setdefault(s, set()).add(a.id)
            elif pair_of(a):
                put_pair.setdefault(s, set()).add(pair_of(a))
    for n in nodes:
        if not isinstance(n, ast.Subscript):
            continue
        if isinstance(n.value, ast.Name):   # L[...]
            lst, e = n.value.id, n.slice
            if (s := item_source(e)):
                add(positions, s, lst)
            if isinstance(e, ast.Name):
                for s, names in put.items():
                    if e.id in names:
                        add(positions, s, lst)
                if e.id in bound:
                    add(positions, bound[e.id], lst)
        elif isinstance(n.value, ast.Subscript) and isinstance(n.value.value, ast.Name):   # L[a][b]
            lst, a, b = n.value.value.id, n.value.slice, n.slice
            if isinstance(a, ast.Name) and isinstance(b, ast.Name):
                if [a.id, b.id, lst] not in cell:
                    cell.append([a.id, b.id, lst])
                for s, pairs in put_pair.items():
                    if (a.id, b.id) in pairs:
                        add(positions, s, lst)
                if (a.id, b.id) in pair_bound:
                    add(positions, pair_bound[(a.id, b.id)], lst)
                elif a.id in bound and b.id in bound and bound[a.id] == bound[b.id]:
                    add(positions, bound[a.id], lst)
    out = {}
    if index:
        out["index"] = {k: v[:16] for k, v in list(index.items())[:16]}
    if cell:
        out["cell"] = cell[:16]
    if positions:
        out["positions"] = {k: v[:16] for k, v in list(positions.items())[:16]}
    return out


class Analysis:
    """What one function's own code says: its loops, the lines that store and read, its roles."""

    def __init__(self, fn, klass):
        self.klass = klass
        self.name = fn.name
        self.is_method = klass is not None and bool(fn.args.args) and fn.args.args[0].arg in ("self", "cls")
        body = list(own(fn))
        loops = sorted((n for n in body if isinstance(n, (ast.For, ast.While))), key=at)
        self.loops = [(n.lineno, n.body[0].lineno, max(getattr(s, "end_lineno", s.lineno) for s in n.body)) for n in loops]
        self.spans = [(n.lineno, n.end_lineno) for n in body if isinstance(n, (ast.ListComp, ast.SetComp, ast.DictComp, ast.GeneratorExp))]
        self.yields = any(isinstance(n, (ast.Yield, ast.YieldFrom)) for n in body)
        self.roles = roles_of(fn)
        self.stores, self.reads = {}, {}   # line -> [(node, is a for loop's target)], line -> [node]
        covered = {id(c) for n in body if isinstance(n, (ast.ListComp, ast.SetComp, ast.DictComp, ast.GeneratorExp, ast.Lambda)) for c in ast.walk(n)}
        parents = {id(c): n for n in body for c in ast.iter_child_nodes(n)}
        for n in sorted((n for n in body if hasattr(n, "lineno") and id(n) not in covered), key=at):
            if isinstance(n, ast.Assign):
                for t in n.targets:
                    self._targets(t)
            elif isinstance(n, ast.AugAssign) or isinstance(n, ast.AnnAssign) and n.value is not None:
                self._targets(n.target)
            elif isinstance(n, ast.NamedExpr):
                self._targets(n.target)
            elif isinstance(n, ast.For):
                self._targets(n.target, loop=True)
            elif isinstance(n, ast.With):
                for item in n.items:
                    if item.optional_vars is not None:
                        self._targets(item.optional_vars)
            if isinstance(n, (ast.Name, ast.Subscript, ast.Attribute)) and isinstance(getattr(n, "ctx", None), ast.Load):
                up = parents.get(id(n))
                if isinstance(up, (ast.Subscript, ast.Attribute)) and up.value is n:
                    continue   # only passed through on the way to another place
                if isinstance(up, ast.Call) and up.func is n:
                    continue
                self.reads.setdefault(n.lineno, []).append(n)

    def _targets(self, t, loop=False):
        if isinstance(t, (ast.Tuple, ast.List)):
            for e in t.elts:
                self._targets(e, loop)
        elif isinstance(t, ast.Starred):
            self._targets(t.value, loop)
        elif isinstance(t, (ast.Name, ast.Subscript, ast.Attribute)):
            self.stores.setdefault(t.lineno, []).append((t, loop))


# ---------------------------------------------------------------- values as words

def number_words(v):
    if isinstance(v, int):
        return str(v)
    if math.isinf(v):
        return "∞" if v > 0 else "-∞"
    if v == int(v):
        return str(int(v))
    text = repr(v)
    if "e" in text or "E" in text:
        from decimal import Decimal
        text = format(Decimal(text), "f")
    return text


def words(v, depth=0):
    """formats/figure.json steps.words."""
    if v is None:
        return "null"
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, (int, float)):
        return number_words(v)
    if isinstance(v, str):
        return json.dumps(v, ensure_ascii=False)
    if depth > 5:
        return "…"
    if isinstance(v, (list, tuple, collections.deque, set, frozenset)):
        items = sorted(v, key=lambda x: (sort_key(x), words(x, depth + 1))) if isinstance(v, (set, frozenset)) else list(v)
        return "[" + ", ".join(words(x, depth + 1) for x in items[:64]) + "]"
    if isinstance(v, dict):
        return "{" + ", ".join(f"{words(k, depth + 1)}: {words(x, depth + 1)}" for k, x in list(v.items())[:64]) + "}"
    fields = getattr(v, "__dict__", {})
    return words(fields["val"], depth + 1) if "val" in fields else type(v).__name__


def sort_key(v):
    """A deterministic order for the members of a set that arrive on one line."""
    if v is None:
        return (0, 0, "")
    if isinstance(v, bool):
        return (1, int(v), "")
    if isinstance(v, (int, float)):
        return (2, v, "")
    if isinstance(v, str):
        return (3, 0, v)
    if isinstance(v, (tuple, list)):
        return (4, 0, json.dumps([sort_key(x) for x in v], default=str))
    return (5, 0, type(v).__name__)


def same(a, b):
    """Two encoded values alike: a number is not a truth value, and a whole number is one value with or without its point."""
    if isinstance(a, bool) != isinstance(b, bool):
        return False
    if isinstance(a, dict) or isinstance(b, dict):
        return isinstance(a, dict) and isinstance(b, dict) and a == b
    if isinstance(a, list) or isinstance(b, list):
        return isinstance(a, list) and isinstance(b, list) and len(a) == len(b) and all(same(x, y) for x, y in zip(a, b))
    return a == b


# ---------------------------------------------------------------- the recorder

class Call:
    def __init__(self, pf, info):
        self.pf, self.info = pf, info
        self.free = frozenset(pf.f_code.co_freevars)
        self.started = False
        self.enter = None
        self.seen = {}            # variable -> its value as last written
        self.last_line = None     # the line of the last event, whatever it folded into
        self.line_frame = None    # the last real frame this call began
        self.passes, self.fresh = {}, {}


class Pending:
    """The frame being collected: the line has started and its effects have not been written yet."""

    def __init__(self, frame, call, stores=(), reads=(), real=True):
        self.frame, self.call, self.stores, self.reads, self.real = frame, call, list(stores), list(reads), real


class Recorder:
    def __init__(self, source, limits=None, cut=False):
        self.limits = {**LIMITS, **(limits or {})}
        self.cut_ok = cut
        self.analyses = {}
        self._analyse(ast.parse(source), None)
        self.ids, self.keep, self.next_id = {}, [], 1
        self.heap = {}        # object id -> its content as last written
        self.order = {}       # set object id -> its members in the order they came
        self.frames, self.stack, self.pending = [], [], None
        self.started = time.monotonic()
        self.events = 0
        self.work = 0
        self.entered = []     # the functions that ran, in order of first call
        self.refusal = None
        self.unwinding = None
        self.stops = False    # keep a run that raised, as a trace ending in an error frame
        self.raised = None    # (the frame the error stands on, the error) of the last error to begin leaving the code
        self.last_error = None
        self.was_cut = False

    # -- the code
    def _analyse(self, node, klass):
        for child in ast.iter_child_nodes(node):
            if isinstance(child, (ast.FunctionDef, ast.AsyncFunctionDef)):
                a = Analysis(child, klass)
                first = min([child.lineno] + [d.lineno for d in child.decorator_list])
                self.analyses[(child.name, first)] = a
                self.analyses[(child.name, child.lineno)] = a
                self._analyse(child, None)
            elif isinstance(child, ast.ClassDef):
                self._analyse(child, child)
            else:
                self._analyse(child, klass)

    # -- values
    def oid(self, obj):
        key = id(obj)
        if key not in self.ids:
            self.ids[key] = f"o{self.next_id}"
            self.next_id += 1
            self.keep.append(obj)
        return self.ids[key]

    def seen_at(self, obj):
        """When the run first met this object. A set holds nodes by memory address, which is new on every run; this order isn't."""
        o = self.ids.get(id(obj)) if hasattr(obj, "__dict__") else None
        return int(o[1:]) if o else self.next_id

    @staticmethod
    def kind(v):
        if isinstance(v, (list, tuple, collections.deque)):
            return "list"
        if isinstance(v, (set, frozenset)):
            return "set"
        if isinstance(v, dict):
            return "map"
        if type(v).__module__ in OWN_MODULES and not isinstance(v, (type, types.FunctionType, types.ModuleType, types.MethodType, types.BuiltinFunctionType)) \
                and (hasattr(v, "__dict__") or hasattr(type(v), "__slots__")):
            return "object"
        return None

    def is_value(self, v):
        """A value the trace can hold. A function, a class and a module are no variable; anything else is not supported."""
        if v is None or isinstance(v, (bool, int, float, str)) or self.kind(v):
            return True
        if callable(v) or isinstance(v, (types.ModuleType, type)):
            return False
        raise Refusal("unsupported", f"a value of type {type(v).__name__}")

    def value(self, v, found):
        if v is None or isinstance(v, (bool, str)):
            return v
        if isinstance(v, int):
            return v
        if isinstance(v, float):
            if math.isnan(v):
                raise Refusal("unsupported", "NaN")
            if math.isinf(v):
                return {"$": "inf" if v > 0 else "-inf"}
            return v
        if self.kind(v) is None:
            raise Refusal("unsupported", f"a value of type {type(v).__name__}")
        o = self.oid(v)
        found.setdefault(o, v)
        return {"$": o}

    def key(self, v, found):
        if isinstance(v, tuple):
            if len(v) > 8 or any(not (x is None or isinstance(x, (bool, int, float, str))) for x in v):
                raise Refusal("unsupported", "a key that is more than a few plain values")
            return [self.key(x, found) for x in v]
        if isinstance(v, (set, frozenset)):
            raise Refusal("unsupported", "a set as a key")
        return self.value(v, found)

    def content(self, o, v, found):
        k = self.kind(v)
        most = self.limits["items"]
        self.work += 1 + (len(v) if k != "object" else 0)
        if self.work > self.limits["work"]:
            raise Refusal("too-slow", "the run is too much to write down")
        if k == "list":
            if len(v) > most:
                raise Refusal("too-big", f"a list of more than {most} items")
            return {"kind": "list", "items": [self.value(x, found) for x in v]}
        if k == "set":
            if len(v) > most:
                raise Refusal("too-big", f"a set of more than {most} members")
            order = self.order.setdefault(o, {})
            now = {json.dumps(self.key(m, found), separators=(",", ":")): m for m in sorted(v, key=lambda m: (sort_key(m), self.seen_at(m), words(m)))}
            for gone in [m for m in order if m not in now]:
                del order[gone]
            for m in now:
                order.setdefault(m, json.loads(m))
            return {"kind": "set", "items": list(order.values())}
        if k == "map":
            if len(v) > most:
                raise Refusal("too-big", f"a map of more than {most} entries")
            return {"kind": "map", "entries": [[self.key(a, found), self.value(b, found)] for a, b in v.items()]}
        if hasattr(v, "__dict__"):
            source = vars(v)
        else:
            source = {s: getattr(v, s) for s in getattr(type(v), "__slots__", ()) if hasattr(v, s)}
        fields = {a: self.value(b, found) for a, b in source.items() if not a.startswith("_") and (self.kind(b) or not callable(b))}
        if len(fields) > 32:
            raise Refusal("too-big", "an object with more than 32 fields")
        return {"kind": "object", "type": type(v).__name__[:40], "fields": fields}

    def own_vars(self, call):
        out = {}
        for n, v in list(call.pf.f_locals.items()):
            if n not in call.free and not n.startswith("__") and self.safe_variable(v):
                out[n] = v
        return out

    def snapshot(self, roots=()):
        """Every started call's own variables, and every object they reach, as the trace writes them."""
        found, names = {}, []
        for call in self.stack:
            if call.started:
                names.append((call, {n: self.value(v, found) for n, v in self.own_vars(call).items()}))
        for r in roots:
            self.value(r, found)
        heap, todo = {}, list(found.items())
        while todo:
            o, v = todo.pop(0)
            if o in heap:
                continue
            more = {}
            heap[o] = self.content(o, v, more)
            if len(heap) > self.limits["objects"]:
                raise Refusal("too-big", f"more than {self.limits['objects']} objects at once")
            todo += [(a, b) for a, b in more.items() if a not in heap]
        return names, heap

    # -- the frame being collected
    def check(self):
        self.events += 1
        if time.monotonic() - self.started > self.limits["seconds"]:
            raise Refusal("too-slow", f"longer than {self.limits['seconds']:g} s")
        # Windows has no `resource`: the runner's Job Object caps the memory there.
        if self.events % 512 == 0 and sys.platform != "win32":
            import resource
            peak = resource.getrusage(resource.RUSAGE_SELF).ru_maxrss   # macOS counts bytes, Linux kilobytes
            if peak / (1024 * 1024 if sys.platform == "darwin" else 1024) > self.limits["memory_mb"]:
                raise Refusal("too-big", "the run holds too much memory")

    def add_frame(self, frame):
        if len(self.frames) >= self.limits["frames"]:
            if self.cut_ok:
                self.was_cut = True   # a class's harness turns every error of a call into a failure, this one included
                raise Cut()
            raise Refusal("too-long", f"more than {self.limits['frames']} lines")
        self.frames.append(frame)

    def finish(self, roots=(), exit_value=None, has_exit=False, loops_ok=False):
        """Writes what the pending line did, as of now. A for loop's target counts as written only when a pass of it began."""
        p = self.pending
        self.pending = None
        names, heap = self.snapshot(roots)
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
                if n not in call.seen or not same(call.seen[n], v):
                    sets[n] = v
            dels += [n for n in call.seen if n not in now]
        for o, c in heap.items():
            if o in self.heap and o not in new:
                self.diff(o, self.heap[o], c, sets, dels)
        self.same_value_writes(p, names, sets, loops_ok)
        if p.reads:
            fr["read"] = p.reads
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
            call.seen = dict(now)
        self.heap.update(heap)

    @staticmethod
    def place(o, key):
        return f"{o}[{json.dumps(key, separators=(',', ':'), ensure_ascii=False)}]"

    def diff(self, o, old, new, sets, dels):
        k = new["kind"]
        if k == "list":
            a, b = old["items"], new["items"]
            if len(b) < len(a):
                dels.append(f"{o}[{len(b)}]")
            for i, x in enumerate(b):
                if i >= len(a) or not same(a[i], x):
                    sets[f"{o}[{i}]"] = x
        elif k == "set":
            for m in new["items"]:
                if not any(same(m, x) for x in old["items"]):
                    sets[self.place(o, m)] = True
            dels += [self.place(o, m) for m in old["items"] if not any(same(m, x) for x in new["items"])]
        elif k == "map":
            before = {json.dumps(key, separators=(",", ":")): v for key, v in old["entries"]}
            now = set()
            for key, v in new["entries"]:
                text = json.dumps(key, separators=(",", ":"))
                now.add(text)
                if text not in before or not same(before[text], v):
                    sets[self.place(o, key)] = v
            dels += [self.place(o, key) for key, _ in old["entries"] if json.dumps(key, separators=(",", ":")) not in now]
        else:
            for f, v in new["fields"].items():
                if f not in old["fields"] or not same(old["fields"][f], v):
                    sets[f"{o}.{f}"] = v
            dels += [f"{o}.{f}" for f in old["fields"] if f not in new["fields"]]

    # -- the line's syntax: places a line wrote that held the value already, and places it read
    def evaluate(self, node, env):
        t = type(node)
        if t is ast.Constant:
            if node.value is None or isinstance(node.value, (bool, int, float, str)):
                return node.value
            raise Unsafe
        if t is ast.Name:
            if node.id in env:
                return env[node.id]
            raise Unsafe
        if t is ast.UnaryOp and isinstance(node.op, (ast.USub, ast.UAdd)):
            v = self.evaluate(node.operand, env)
            if isinstance(v, bool) or not isinstance(v, (int, float)):
                raise Unsafe
            return -v if isinstance(node.op, ast.USub) else v
        if t is ast.BinOp and isinstance(node.op, (ast.Add, ast.Sub)):
            a, b = self.evaluate(node.left, env), self.evaluate(node.right, env)
            if any(isinstance(x, bool) or not isinstance(x, (int, float)) for x in (a, b)):
                raise Unsafe
            return a + b if isinstance(node.op, ast.Add) else a - b
        if t is ast.Tuple:
            return tuple(self.evaluate(e, env) for e in node.elts)
        if t is ast.Attribute:
            base = self.evaluate(node.value, env)
            d = getattr(base, "__dict__", None)
            if self.kind(base) == "object" and d is not None and node.attr in d:
                return d[node.attr]
            raise Unsafe
        if t is ast.Subscript and not isinstance(node.slice, ast.Slice):
            base, idx = self.evaluate(node.value, env), self.evaluate(node.slice, env)
            if isinstance(base, (list, tuple, collections.deque, str)):
                if isinstance(idx, bool) or not isinstance(idx, int) or not -len(base) <= idx < len(base):
                    raise Unsafe
                return base[idx]
            if isinstance(base, dict):
                try:
                    if idx in base:
                        return dict.__getitem__(base, idx)
                except TypeError:
                    pass
        raise Unsafe

    def place_of(self, node, env):
        """(container, the place as the trace writes it, how to read it again) for a subscript or an attribute, or Unsafe."""
        base = self.evaluate(node.value, env)
        if id(base) not in self.ids:
            raise Unsafe
        o = self.ids[id(base)]
        if isinstance(node, ast.Attribute):
            if self.kind(base) != "object":
                raise Unsafe
            return base, f"{o}.{node.attr}", ("attr", node.attr)
        if isinstance(node.slice, ast.Slice):
            raise Unsafe
        idx = self.evaluate(node.slice, env)
        if isinstance(base, (list, tuple, collections.deque)):
            if isinstance(idx, bool) or not isinstance(idx, int) or not -len(base) <= idx < len(base):
                raise Unsafe
            pos = idx if idx >= 0 else len(base) + idx
            return base, f"{o}[{pos}]", ("pos", pos)
        if isinstance(base, dict):
            found = {}
            key = self.key(idx, found)
            if any(id(x) not in self.ids for x in found.values()):
                raise Unsafe
            return base, self.place(o, key), ("key", idx)
        raise Unsafe

    def known(self, v):
        """The value as the trace writes it, when every object in it is already written."""
        if v is None or isinstance(v, (bool, int, str)):
            return v
        if isinstance(v, float):
            if math.isnan(v):
                raise Unsafe
            return {"$": "inf" if v > 0 else "-inf"} if math.isinf(v) else v
        if self.kind(v) and id(v) in self.ids:
            return {"$": self.ids[id(v)]}
        raise Unsafe

    def at_line(self, call, line):
        """What the code of a line writes and reads, worked out as the line starts: (the places it stores, the places it read)."""
        env = dict(call.pf.f_locals)
        stores, reads, seen = [], [], set()
        for node, is_loop in call.info.stores.get(line, ()):
            try:
                if isinstance(node, ast.Name):
                    stores.append(("name", node.id, is_loop))
                else:
                    base, text, how = self.place_of(node, env)
                    stores.append(("place", text, base, how, is_loop))
            except (Unsafe, Refusal, KeyError, TypeError, IndexError, ValueError):
                continue
        for node in call.info.reads.get(line, ()):
            try:
                if isinstance(node, ast.Name):
                    v = env[node.id]
                    if not (v is None or isinstance(v, (bool, int, float, str)) or self.kind(v)):
                        continue
                    text = node.id
                else:
                    text = self.place_of(node, env)[1]
            except (Unsafe, Refusal, KeyError, TypeError, IndexError, ValueError):
                continue
            if text not in seen:
                seen.add(text)
                reads.append(text)
        return stores, reads[:16]

    def same_value_writes(self, p, names, sets, loops_ok):
        for store in p.stores:
            if store[-1] and not loops_ok:
                continue
            try:
                if store[0] == "name":
                    for call, now in reversed(names):
                        if store[1] in now and (call is p.call or store[1] in p.call.free):
                            sets.setdefault(store[1], now[store[1]])
                            break
                else:
                    _, text, base, how, _ = store
                    if how[0] == "attr":
                        v = vars(base)[how[1]]
                    elif how[0] == "pos":
                        v = base[how[1]]
                    else:
                        v = dict.__getitem__(base, how[1])
                    sets.setdefault(text, self.known(v))
            except (Unsafe, KeyError, IndexError, TypeError):
                continue

    # -- the events
    def global_trace(self, pf, event, arg):
        if event != "call":
            return None
        code = pf.f_code
        if code.co_filename != SOURCE or code.co_name.startswith("<"):
            return None
        return self.guarded(self.on_call, pf)

    def local_trace(self, pf, event, arg):
        if event == "line":
            self.guarded(self.on_line, pf)
        elif event == "return":
            self.guarded(self.on_return, pf, arg)
        elif event == "exception":
            self.unwinding = pf
            self.last_error = arg[1]
        return self.local_trace

    def guarded(self, fn, *args):
        try:
            return fn(*args)
        except Refusal as r:
            self.refusal = self.refusal or r
            raise
        except Cut:
            raise
        except Exception:
            self.refusal = self.refusal or Fault(traceback.format_exc()[-1500:])
            raise self.refusal

    def on_call(self, pf):
        info = self.analyses.get((pf.f_code.co_name, pf.f_code.co_firstlineno))
        if info is None:
            raise Fault(f"no analysis of {pf.f_code.co_name} at line {pf.f_code.co_firstlineno}")
        if info.yields or pf.f_code.co_flags & 0x2A0:   # generator, coroutine, async generator
            raise Refusal("unsupported", f"{pf.f_code.co_name} is a generator")
        if len(self.stack) >= self.limits["depth"]:
            raise Refusal("too-deep", f"more than {self.limits['depth']} calls on the stack")
        self.check()
        self.finish()
        self.stack.append(Call(pf, info))
        if pf.f_code.co_name not in self.entered:
            self.entered.append(pf.f_code.co_name)
        return self.local_trace

    def enter_of(self, call):
        pf = call.pf
        code = pf.f_code
        names = list(code.co_varnames[:code.co_argcount + code.co_kwonlyargcount])
        if code.co_flags & 0x04:
            names.append(code.co_varnames[len(names)])
        if code.co_flags & 0x08:
            names.append(code.co_varnames[len(names)])
        found = {}
        args = [[n, self.value(pf.f_locals[n], found)] for n in names if n in pf.f_locals]
        shown = [words(pf.f_locals[n]) for n, _ in args]
        info = call.info
        if code.co_name == "__init__" and info.klass is not None:
            text = f"{info.klass.name}({', '.join(shown[1:])})"
        elif info.is_method:
            text = f"{code.co_name}({', '.join(shown[1:])})"
        else:
            text = f"{code.co_name}({', '.join(shown)})"
        if len(text) > 120:
            text = text[:119] + "…"
        enter = {"fn": code.co_name, "text": text, "args": args}
        shares = [n for n in code.co_freevars if n in pf.f_locals and self.safe_variable(pf.f_locals[n])]
        if shares:
            enter["shares"] = shares
        return enter

    def safe_variable(self, v):
        """Whether a variable is one the trace holds. An iterator, a range, a dictionary's view, a pattern and the like are no variable
        of the trace: they are left out, and what the code does with them shows in the lines that use them."""
        try:
            return self.is_value(v)
        except Refusal:
            return False

    def on_line(self, pf):
        self.check()
        call = self.stack[-1] if self.stack else None
        if call is None or call.pf is not pf:
            return
        self.unwinding = None
        line = pf.f_lineno
        for lo, hi in call.info.spans:
            if lo <= line <= hi and call.last_line is not None and lo <= call.last_line <= hi:
                call.last_line = line
                return   # a comprehension's own lines are folded into the line that ran it
        first = not call.started
        # The line before a body line, when it was a loop's header, started a pass: that frame carries the pass.
        prev, passed = call.line_frame, False
        for i, (head, b0, b1) in enumerate(call.info.loops):
            if line == head:
                call.fresh[i] = not (call.last_line is not None and b0 <= call.last_line <= b1)
            if prev is not None and prev["line"] == head and line != head and b0 <= line <= b1:
                n = 0 if call.fresh.get(i, True) else call.passes.get(i, -1) + 1
                call.fresh[i], call.passes[i], passed = False, n, True
                prev["loop"] = n
                if i:
                    prev["of"] = i
        self.finish(loops_ok=passed)
        frame = {"line": line}
        call.last_line, call.line_frame = line, frame
        if first:
            call.started = True
            call.enter = self.enter_of(call)
            frame["enter"] = call.enter
            names, heap = self.snapshot()
            new = {o: c for o, c in heap.items() if o not in self.heap}
            if new:
                frame["new"] = new
            self.baseline(names, heap)
        stores, reads = self.at_line(call, line)
        self.pending = Pending(frame, call, stores, reads)

    def on_return(self, pf, arg):
        call = self.stack[-1] if self.stack else None
        if call is None or call.pf is not pf:
            return
        if self.unwinding is pf:
            if not self.stops or not isinstance(self.last_error, Exception):
                raise Refusal("error", f"{pf.f_code.co_name} stopped with an error")
            self.leave_with_error(call)
            return
        self.check()
        out = self.value(arg, {})
        if self.pending is None or self.pending.call is not call:
            self.pending = Pending({"line": call.last_line or pf.f_lineno}, call, real=False)
        self.finish(roots=(arg,), exit_value=out, has_exit=True)
        self.stack.pop()
        if self.stack:
            caller = self.stack[-1]
            self.pending = Pending({"line": caller.last_line}, caller, real=False)

    def stopped_at(self):
        """The frame the run's error stands on, with the error written on it, when the run was asked to keep one and the error that
        ended it began at the last line the code ran; else None."""
        if not self.stops or self.raised is None or not self.frames or self.frames[-1] is not self.raised[0]:
            return None
        frame, error = self.raised
        frame["error"] = error_text(error)
        return frame

    def leave_with_error(self, call):
        """An error leaves this call. Where it began (this call's line is still pending) that line becomes a frame, in the state it
        was in when the line raised, and the error is kept to stand on it; further out the calls only end. Whether the error ends
        the run is known when it leaves the code: a call further out may catch it and go on."""
        p = self.pending
        if p is not None and p.call is call:
            p.frame["error"] = ""   # a frame counts when it has a key; the text is written when the run is known to end here
            self.finish()
            self.raised = (p.frame, self.last_error)
        self.pending = None
        self.stack.pop()

    def roles(self):
        out = {}
        for name in self.entered:
            for (n, _), a in self.analyses.items():
                if n == name and a.roles and name not in out:
                    out[name] = a.roles
        return dict(list(out.items())[:16])


PATH = re.compile(r"(?:[A-Za-z]:)?(?:/[\w.\-~+@]+){2,}/?|(?:[\w.\-]+/){2,}[\w.\-]*")


def error_text(error):
    """Class: message as the trace holds it: the first line of the message, no path, at most 200 characters."""
    message = " ".join(str(error).split("\n")[0].split())
    message = PATH.sub("a file", message)
    text = f"{type(error).__name__}: {message}" if message else type(error).__name__
    return text[:200]


def ordered(frame):
    return {k: frame[k] for k in KEY_ORDER if k in frame}


def base_type(text):
    t = harness.parse_type(text)
    while isinstance(t, tuple):
        t = t[1]
    return t


def reading(spec):
    """("function", its signature) or ("design", the class's), or a refusal when the question hands over objects with state of
    their own."""
    sig = spec["signature"]
    if sig["kind"] == "function":
        f = sig["function"]
        types = [p["type"] for p in f["params"]] + [f["returns"]]
        kind, details = "function", f
    elif sig["kind"] == "design":
        d = sig["design"]
        types = [p["type"] for p in d["constructor"]] + [t for m in d["methods"] for t in [m["returns"], *(p["type"] for p in m["params"])]]
        kind, details = "design", d
    else:
        raise Refusal("unsupported", f"a signature of kind {sig['kind']}")
    hit = sorted({base_type(t) for t in types} & UNWALKED)
    if hit:
        raise Refusal("unsupported", f"{hit[0]} is an object with state of its own")
    return kind, details


def record(spec):
    """One record in, one answer out."""
    if os.environ.get("PYTHONHASHSEED") != "0":
        raise Fault("PYTHONHASHSEED must be 0, or the order of a set of texts differs from one run to the next")
    started = time.monotonic()
    try:
        kind, f = reading(spec)
        design = kind == "design"
        name = f["className"] if design else f["name"]
        args = spec["args"]
        if isinstance(args, dict):
            args = [args["calls"], args["inputs"]] if design else [args[p["name"]] for p in f["params"]]
        if len(json.dumps(args)) > 64 * 1024:
            raise Refusal("too-big", "the input is longer than 64 KB")
        try:
            # Postponed annotations, so `TreeNode | None` loads on a Python before 3.10; line numbers don't move.
            code = compile(spec["source"], SOURCE, "exec", flags=__future__.annotations.compiler_flag, dont_inherit=True)
        except SyntaxError as e:
            raise Refusal("error", f"the code does not compile: {e.msg}")
        rec = Recorder(spec["source"], spec.get("limits"), spec.get("cut", False))
        rec.stops = bool(spec.get("stops", False))
        module = types.ModuleType("solution")
        sys.modules["solution"] = module
        ns = module.__dict__
        ns.update(ListNode=harness.ListNode, TreeNode=harness.TreeNode)
        exec(harness.PRELUDE, ns)
        ns.update(harness.PROVIDED[k] for k in harness.kinds_used(spec["signature"]) if k in harness.PROVIDED)
        # id() is a memory address, new on every run, so a map keyed by id(node) would record different bytes each time.
        # The code gets small numbers instead, in the order it first asks; each object is held so no number is reused.
        numbered, held = {}, []
        def stable_id(obj):
            key = id(obj)
            if key not in numbered:
                numbered[key] = len(numbered) + 1
                held.append(obj)
            return numbered[key]
        ns["id"] = stable_id
        try:
            exec(code, ns)
        except BaseException as e:  # noqa: BLE001
            raise Refusal("error", f"the code does not load: {harness.describe(e)}"[:300])
        target = ns.get(name)
        if design and not isinstance(target, type):
            raise Refusal("error", f"no class named {name}")
        if not design and not callable(target):
            raise Refusal("error", f"no function named {name}")
        random.seed(0)
        sink = harness.Capture(1024)
        out, err, sys.stdout, sys.stderr = sys.stdout, sys.stderr, sink, sink
        timer, cut = False, False
        # Windows has no SIGALRM: the per-line check above and the runner's wall-clock kill stand in for it.
        if threading.current_thread() is threading.main_thread() and hasattr(signal, "setitimer"):
            def alarm(*_):
                rec.refusal = rec.refusal or Refusal("too-slow", f"longer than {rec.limits['seconds']:g} s")
                raise rec.refusal
            signal.signal(signal.SIGALRM, alarm)
            signal.setitimer(signal.ITIMER_REAL, rec.limits["seconds"] + 1)
            timer = True

        def traced(*a):
            nonlocal cut
            rec.started = time.monotonic()
            sys.settrace(rec.global_trace)
            try:
                return target(*a)
            except Cut:
                cut = True
            finally:
                sys.settrace(None)

        actual, stopped = None, None
        try:
            try:
                if design:
                    # The whole test is traced, every call it makes; the harness's own frames are not the solution's, so they
                    # stay out. Its class path turns the recorder's own signals into failures: they are told apart below.
                    rec.started = time.monotonic()
                    sys.settrace(rec.global_trace)
                    try:
                        actual, _ = harness.call_design(target, f, args, {m["name"]: m["name"] for m in f["methods"]})
                    finally:
                        sys.settrace(None)
                else:
                    actual, _ = harness.call_function(traced, f, args, {})
            except harness.CaseFailure as e:
                if rec.refusal:
                    raise rec.refusal
                if rec.was_cut:
                    cut = True
                else:
                    stopped = rec.stopped_at()
                    if stopped is None:
                        raise Refusal("error", str(e.message)[:300])
            except Cut:
                cut = True
        finally:
            sys.settrace(None)
            sys.stdout, sys.stderr = out, err
            if timer:
                signal.setitimer(signal.ITIMER_REAL, 0)
        if rec.refusal:
            raise rec.refusal
        for frame in rec.frames:
            if frame is not stopped:
                frame.pop("error", None)   # an error that a call further out caught, and the run went on
        if not rec.frames or "enter" not in rec.frames[0]:
            if design:
                raise Refusal("error", f"{name} ran no line of its own")
            if getattr(target, "__code__", None) is not None and target.__code__.co_flags & 0x2A0:
                raise Refusal("unsupported", f"{name} is a generator")
            raise Refusal("error", "the function ran no line of its own")
        if not cut and stopped is None and not design:
            # The harness judges its encoded answer: in-place mutations, empty linked lists and large integers can differ
            # from the Python return value that the return trace event saw.
            last = rec.frames[-1]
            exit_value = last.get("exit")
            held = rec.heap.get(exit_value.get("$")) if isinstance(exit_value, dict) else None
            already_encoded = same(exit_value, actual) or (held is not None and held["kind"] == "list" and same(held["items"], actual))
            if not already_encoded:
                _, heap = rec.snapshot((actual,))
                new = {o: c for o, c in heap.items() if o not in rec.heap}
                if new:
                    last["new"] = {**last.get("new", {}), **new}
                last["exit"] = rec.value(actual, {})
        trace = {"format": 1, "solution": spec.get("solution", "yours"), "test": spec.get("test", "given"), "language": "python",
                 "runtime": f"python {sys.version_info.major}.{sys.version_info.minor}.{sys.version_info.micro}",
                 "entry": name, "frames": [ordered(x) for x in rec.frames]}
        roles = rec.roles()
        if roles:
            trace["roles"] = roles
        if cut:
            trace["cut"] = True
        elif stopped is None:
            trace["result"] = actual
        return {"trace": trace, "actual": None if stopped is not None else actual, "seconds": round(time.monotonic() - started, 3)}
    except Fault:
        raise
    except Refusal as r:
        return {"refused": {"code": r.code, "why": r.why[:300]}}
    except RecursionError:
        return {"refused": {"code": "too-deep", "why": "the run nests deeper than the recorder allows"}}
    finally:
        sys.modules.pop("solution", None)


def main():
    spec = json.loads(Path(sys.argv[1]).read_text(encoding="utf-8"))
    many = isinstance(spec, list)
    answers = [record(one) for one in (spec if many else [spec])]
    Path(sys.argv[2]).write_text(json.dumps(answers if many else answers[0], ensure_ascii=True, separators=(",", ":")), encoding="utf-8")


if __name__ == "__main__":
    main()
