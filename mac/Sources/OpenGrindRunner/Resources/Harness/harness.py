"""OpenGrind test harness for Python solutions.

Used verbatim for every problem: everything problem-specific comes from the spec file.
Protocol (shared by every language, see docs/mac/modules/runner.md):

    python3 harness.py spec.json results.jsonl START

The candidate's code is solution.py in the working directory. One JSON object per line
goes to the results file and nowhere else, so whatever the candidate prints cannot
corrupt the results.
"""

import codecs
import io
import json
import math
import os
import random
import re
import sys
import threading
import time
import traceback
import types

SOURCE_FILE = "solution.py"
# Every file of the candidate's project, as paths relative to the workspace. Set from the spec.
PROJECT_FILES = {SOURCE_FILE}
RELATIVE_PATHS = {}

# What a judge-style Python environment has in scope without imports. Star imports
# are limited to modules that shadow no builtins (`from math import *` would replace
# the three-argument `pow`).
PRELUDE = """
from typing import *
from collections import *
from heapq import *
from bisect import *
from functools import *
from itertools import *
from math import inf, gcd, ceil, floor, sqrt, isqrt, log, log2, comb, factorial
import collections, heapq, bisect, functools, itertools, math, string, re, random
"""

# Recursion this deep is legitimate in interview problems (DFS over 10^5 nodes). The
# worker thread gets a large stack so older CPython versions, which use the C stack
# for every Python call, hit RecursionError before they overflow it.
RECURSION_LIMIT = 200_000
# Windows' CPython takes a thread stack below 256 MB.
WORKER_STACK_BYTES = (255 if sys.platform == "win32" else 512) * 1024 * 1024
MAX_NODES = 1_000_000
INT64_MIN, INT64_MAX = -(1 << 63), (1 << 63) - 1
SURROGATES = re.compile(r"[\ud800-\udfff]")


class ListNode:
    def __init__(self, val=0, next=None):
        self.val = val
        self.next = next

    def __repr__(self):
        values, node = [], self
        while node is not None and len(values) < 20:
            values.append(repr(node.val))
            node = node.next
        return "ListNode(" + " -> ".join(values) + (" -> ..." if node is not None else "") + ")"


class TreeNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right

    def __repr__(self):
        return f"TreeNode({self.val!r})"


class CaseFailure(Exception):
    """A test case that raised. `partial` holds design-problem outputs before the failure."""

    def __init__(self, message, kind="exception", partial=None):
        super().__init__(message)
        self.message = message
        self.kind = kind
        self.partial = partial


class Capture(io.TextIOBase):
    """Collects what the candidate prints during one test, up to a limit.

    It has what a real text stdout has, because fast-output habits reach for it:
    `sys.stdout.buffer.write(b"...")`, `sys.stdout.encoding`.
    """

    encoding = "utf-8"
    errors = "replace"

    def __init__(self, limit):
        self.limit = limit
        self.buffer = CaptureBuffer(self)
        self.reset()

    def reset(self):
        self.parts = []
        self.size = 0
        self.truncated = False
        self.buffer.reset()

    def writable(self):
        return True

    def write(self, text):
        if not isinstance(text, str):
            raise TypeError(f"write() argument must be str, not {type(text).__name__}")
        room = self.limit - self.size
        if room > 0:
            piece = text[:room]
            self.parts.append(piece)
            self.size += len(piece)
        if len(text) > max(room, 0):
            self.truncated = True
        return len(text)

    def text(self):
        return "".join(self.parts)


class CaptureBuffer(io.BufferedIOBase):
    """`sys.stdout.buffer`: bytes are decoded and captured like printed text."""

    def __init__(self, capture):
        super().__init__()
        self.capture = capture
        self.reset()

    def reset(self):
        # Incremental, so a character split across two writes survives.
        self.decoder = codecs.getincrementaldecoder("utf-8")("replace")

    def writable(self):
        return True

    def write(self, data):
        data = bytes(data)
        self.capture.write(self.decoder.decode(data))
        return len(data)


# ---------------------------------------------------------------- kinds
#
# The classes and globals interview questions hand over, with the names candidates know. Several
# kinds' classes are all `Node`; a solution only sees the ones its signature uses.

class KindNode:
    def __repr__(self):
        return f"Node({self.val!r})"


class GraphNode(KindNode):
    def __init__(self, val=0, neighbors=None):
        self.val = val
        self.neighbors = neighbors if neighbors is not None else []


class NaryNode(KindNode):
    def __init__(self, val=None, children=None):
        self.val = val
        self.children = children if children is not None else []


class RandomNode(KindNode):
    def __init__(self, x=0, next=None, random=None):
        self.val = x
        self.next = next
        self.random = random


class NextNode(KindNode):
    def __init__(self, val=0, left=None, right=None, next=None):
        self.val = val
        self.left = left
        self.right = right
        self.next = next


class LevelNode(KindNode):
    def __init__(self, val=0, prev=None, next=None, child=None):
        self.val = val
        self.prev = prev
        self.next = next
        self.child = child


class DListNode(KindNode):
    def __init__(self, val=0, prev=None, next=None):
        self.val = val
        self.prev = prev
        self.next = next


class TreeListNode(KindNode):
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


class QuadNode(KindNode):
    def __init__(self, val=False, is_leaf=False, top_left=None, top_right=None, bottom_left=None, bottom_right=None):
        self.val = val
        self.is_leaf = is_leaf
        self.top_left = top_left
        self.top_right = top_right
        self.bottom_left = bottom_left
        self.bottom_right = bottom_right


# Error messages and printed types should say the name the candidate uses.
for _node in (GraphNode, NaryNode, RandomNode, NextNode, LevelNode, DListNode, TreeListNode, QuadNode):
    _node.__name__ = _node.__qualname__ = "Node"


class NestedInteger:
    def __init__(self, value=None):
        self._integer = value
        self._list = []

    def is_integer(self):
        return self._integer is not None

    def get_integer(self):
        return self._integer

    def set_integer(self, value):
        self._integer = value

    def add(self, elem):
        self._list.append(elem)

    def get_list(self):
        return self._list if self._integer is None else []

    def __repr__(self):
        return f"NestedInteger({self._integer if self._integer is not None else self._list!r})"


class Employee:
    def __init__(self, id=0, importance=0, subordinates=None):
        self.id = id
        self.importance = importance
        self.subordinates = subordinates if subordinates is not None else []


class Limit:
    """Calls to one provided function, against the test's maxCalls. Going over fails the test even
    if the candidate's code catches the exception."""

    def __init__(self, value=None, most=None):
        self.value = value
        self.most = most
        self.calls = 0

    def count(self, name):
        self.calls += 1
        if self.most is not None and self.calls > self.most:
            exc = RuntimeError(f"called {name} more than {self.most} times")
            if Case.current.misuse is None:
                Case.current.misuse = exc
            raise exc


class MountainArray:
    def __init__(self, values, most=None):
        self._values = values
        self._gets = Limit(most=most)

    def get(self, index):
        self._gets.count("get")
        if not 0 <= index < len(self._values):
            raise IndexError(f"get({index}) is out of range")
        return self._values[index]

    def length(self):
        return len(self._values)


class Master:
    def __init__(self, secret, guesses):
        self._secret = secret
        self._left = guesses
        self._found = False

    def guess(self, word):
        self._left -= 1
        if self._left < 0 or len(word) != len(self._secret):
            return -1
        if word == self._secret:
            self._found = True
        return sum(a == b for a, b in zip(word, self._secret))


FORMULAS = {
    1: lambda x, y: x + y, 2: lambda x, y: x * y, 3: lambda x, y: x * x + y,
    4: lambda x, y: x + y * y, 5: lambda x, y: x * x + y * y, 6: lambda x, y: x * y + x + y,
    7: lambda x, y: 2 * x + 3 * y, 8: lambda x, y: x * x * x + y, 9: lambda x, y: x + y * y * y,
}


class CustomFunction:
    def __init__(self, formula):
        self._f = FORMULAS[formula]

    def f(self, x, y):
        return self._f(x, y)


class Iterator:
    # It replaces typing.Iterator in the solution's namespace; `Iterator[int]` annotations still work.
    __class_getitem__ = classmethod(lambda cls, item: cls)

    def __init__(self, values):
        self._values = values
        self._at = 0

    def has_next(self):
        return self._at < len(self._values)

    def next(self):
        if self._at >= len(self._values):
            raise IndexError("next() called with no elements left")
        self._at += 1
        return self._values[self._at - 1]


class BinaryMatrix:
    def __init__(self, rows, most=None):
        self._rows = rows
        self._gets = Limit(most=most)

    def get(self, row, col):
        self._gets.count("get")
        if not (0 <= row < len(self._rows) and 0 <= col < len(self._rows[row])):
            raise IndexError(f"get({row}, {col}) is out of range")
        return self._rows[row][col]

    def dimensions(self):
        return [len(self._rows), len(self._rows[0]) if self._rows else 0]


class HtmlParser:
    def __init__(self, links, most=None):
        self._links = links
        self._calls = Limit(most=most)

    def get_urls(self, url):
        self._calls.count("get_urls")
        return list(self._links.get(url, []))


class ArrayReader:
    def __init__(self, values, most=None):
        self._values = values
        self._calls = Limit(most=most)

    def length(self):
        return len(self._values)

    def _at(self, i):
        if not 0 <= i < len(self._values):
            raise IndexError(f"index {i} is out of range")
        return self._values[i]

    def query(self, a, b, c, d):
        """Four increasing indices of a 0/1 array: 4 if the values are all equal, 2 if three are, 0 if two and two."""
        self._calls.count("query")
        if not a < b < c < d:
            raise ValueError("query needs four different indices in increasing order")
        ones = sum(self._at(i) for i in (a, b, c, d))
        return 4 if ones in (0, 4) else 2 if ones in (1, 3) else 0

    def compare_sub(self, l, r, x, y):
        """1, 0 or -1: the sum of l..r against the sum of x..y (inclusive, equally long)."""
        self._calls.count("compare_sub")
        if not (l <= r and x <= y and r - l == y - x):
            raise ValueError("compare_sub needs two ranges of the same length")
        left = sum(self._at(i) for i in range(l, r + 1))
        right = sum(self._at(i) for i in range(x, y + 1))
        return (left > right) - (left < right)


class Sea:
    def __init__(self, ships, most=None):
        self._ships = ships
        self._calls = Limit(most=most)

    def has_ships(self, top_right, bottom_left):
        self._calls.count("has_ships")
        if top_right[0] < bottom_left[0] or top_right[1] < bottom_left[1]:
            raise ValueError("has_ships needs top_right to be above and to the right of bottom_left")
        return any(bottom_left[0] <= x <= top_right[0] and bottom_left[1] <= y <= top_right[1] for x, y in self._ships)


class GridMaster:
    """A hidden grid of costs (0 is a wall); the code starts at one cell and looks for the target."""
    STEPS = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}

    def __init__(self, grid, start, target, most=None):
        self._grid = grid
        self._at = tuple(start)
        self._target = tuple(target)
        self._calls = Limit(most=most)

    def _next(self, direction):
        if direction not in self.STEPS:
            raise ValueError(f"direction {direction!r} is not one of U, D, L, R")
        row, col = self._at[0] + self.STEPS[direction][0], self._at[1] + self.STEPS[direction][1]
        open_cell = 0 <= row < len(self._grid) and 0 <= col < len(self._grid[row]) and self._grid[row][col] > 0
        return (row, col) if open_cell else None

    def can_move(self, direction):
        self._calls.count("can_move")
        return self._next(direction) is not None

    def move(self, direction):
        """Moves and returns the cost of the cell moved to, or -1 (and stays) if it is a wall or off the grid."""
        self._calls.count("move")
        to = self._next(direction)
        if to is None:
            return -1
        self._at = to
        return self._grid[to[0]][to[1]]

    def is_target(self):
        self._calls.count("is_target")
        return self._at == self._target


class Robot:
    """A robot facing up on a hidden grid (1 is open, 0 is a wall). Calls to any method count against maxCalls.
    As an answer: whether it cleaned every cell it could reach."""
    STEPS = ((-1, 0), (0, 1), (1, 0), (0, -1))

    def __init__(self, grid, row, col, most=None):
        self._grid = grid
        self._origin = self._at = (row, col)
        self._facing = 0
        self._cleaned = set()
        self._calls = Limit(most=most)

    def move(self):
        self._calls.count("move")
        row, col = self._at[0] + self.STEPS[self._facing][0], self._at[1] + self.STEPS[self._facing][1]
        if 0 <= row < len(self._grid) and 0 <= col < len(self._grid[row]) and self._grid[row][col] == 1:
            self._at = (row, col)
            return True
        return False

    def turn_left(self):
        self._calls.count("turn_left")
        self._facing = (self._facing + 3) % 4

    def turn_right(self):
        self._calls.count("turn_right")
        self._facing = (self._facing + 1) % 4

    def clean(self):
        self._calls.count("clean")
        self._cleaned.add(self._at)

    def _done(self):
        seen, stack = {self._origin}, [self._origin]
        while stack:
            row, col = stack.pop()
            for dr, dc in self.STEPS:
                n = (row + dr, col + dc)
                if n not in seen and 0 <= n[0] < len(self._grid) and 0 <= n[1] < len(self._grid[n[0]]) and self._grid[n[0]][n[1]] == 1:
                    seen.add(n)
                    stack.append(n)
        return seen <= self._cleaned


class FileText:
    """The text read4 reads from, four characters at a time."""

    def __init__(self, text):
        self.text = text
        self.at = 0


def read4(buf4):
    file = provided("read4", "read4")
    chunk = file.text[file.at:file.at + 4]
    file.at += len(chunk)
    for i, c in enumerate(chunk):
        buf4[i] = c
    return len(chunk)


def provided(kind, name):
    """The running test's value behind a provided global, after counting this call."""
    limit = Case.current.globals[kind]
    limit.count(name)
    return limit.value


def is_bad_version(version):
    return version >= provided("badversion", "is_bad_version")


def guess(num):
    pick = provided("guessgame", "guess")
    return -1 if num > pick else 1 if num < pick else 0


def rand7():
    return provided("rand7", "rand7").randint(1, 7)


# kind -> the name a solution sees and what it is.
PROVIDED = {
    "graph": ("Node", GraphNode), "narytree": ("Node", NaryNode), "randomlist": ("Node", RandomNode),
    "nexttree": ("Node", NextNode), "multilevel": ("Node", LevelNode), "quadtree": ("Node", QuadNode),
    "dlist": ("Node", DListNode), "treelist": ("Node", TreeListNode),
    "nested": ("NestedInteger", NestedInteger), "employee": ("Employee", Employee),
    "mountain": ("MountainArray", MountainArray), "master": ("Master", Master),
    "formula": ("CustomFunction", CustomFunction), "iterator": ("Iterator", Iterator),
    "matrix": ("BinaryMatrix", BinaryMatrix), "pages": ("HtmlParser", HtmlParser), "reader": ("ArrayReader", ArrayReader),
    "sea": ("Sea", Sea), "gridmaster": ("GridMaster", GridMaster), "robot": ("Robot", Robot),
    "badversion": ("is_bad_version", is_bad_version), "guessgame": ("guess", guess), "rand7": ("rand7", rand7),
    "read4": ("read4", read4),
}
GLOBALS = ("badversion", "guessgame", "rand7", "read4")
REFERENCE = re.compile(r"(\w+)\[(\d+)\]\Z")


class Case:
    """What one test built: each argument's nodes by position (for "name[i]" references and
    returnsNode), every node built (for returnsCopy), and the provided globals' state."""

    current = None

    def __init__(self):
        self.positions = {}
        self.built = []
        self.globals = {}
        self.misuse = None
        Case.current = self

    def keep(self, name, nodes):
        self.built.append(nodes)
        if name is not None:
            self.positions[name] = nodes

    def node(self, ref):
        match = REFERENCE.match(ref)
        nodes = self.positions.get(match.group(1)) if match else None
        i = int(match.group(2)) if match else -1
        if nodes is None or not 0 <= i < len(nodes) or nodes[i] is None:
            raise CaseFailure(f"test data: {ref} is not a node", "internal")
        return nodes[i]

    def input_ids(self):
        return {id(n) for nodes in self.built for n in nodes if n is not None}

    def reference(self, node, params):
        """A returned node -> where it is: the first argument holding it, and its position there."""
        if node is None:
            return None
        for p in params:
            for i, n in enumerate(self.positions.get(p["name"], ())):
                if n is node:
                    return f"{p['name']}[{i}]"
        return "a node that isn't in the input"


# ---------------------------------------------------------------- types and values

def parse_type(text):
    text = text.strip()
    if text.startswith("list<") and text.endswith(">"):
        return ("list", parse_type(text[5:-1]))
    return text


# The builders return (first node, the node at each position): a list's index, a tree's index in
# level order (nulls count, as None), a record's index.

def build_list(values, make=ListNode):
    nodes = [make(value) for value in values or []]
    for node, after in zip(nodes, nodes[1:]):
        node.next = after
    return (nodes[0] if nodes else None), nodes


def build_tree(values, make=TreeNode):
    positions = [None] * len(values or [])
    if not values or values[0] is None:
        return None, positions
    root = positions[0] = make(values[0])
    queue, front, i = [root], 0, 1
    while front < len(queue) and i < len(values):
        node = queue[front]
        front += 1
        if i < len(values) and values[i] is not None:
            node.left = positions[i] = make(values[i])
            queue.append(node.left)
        i += 1
        if i < len(values) and values[i] is not None:
            node.right = positions[i] = make(values[i])
            queue.append(node.right)
        i += 1
    return root, positions


def at(nodes, position):
    """The node a record names by position; null is no node."""
    if position is None:
        return None
    if not isinstance(position, int) or not 0 <= position < len(nodes):
        raise CaseFailure(f"test data: there is no node at position {position}", "internal")
    return nodes[position]


def build_graph(records, make=GraphNode, field="neighbors"):
    records = records or []
    nodes = [make(r[0]) for r in records]
    for node, r in zip(nodes, records):
        setattr(node, field, [at(nodes, p) for p in r[1]])
    return (nodes[0] if nodes else None), nodes


def build_random_list(records):
    records = records or []
    head, nodes = build_list([r[0] for r in records], RandomNode)
    for node, r in zip(nodes, records):
        node.random = at(nodes, r[1])
    return head, nodes


def build_multilevel(records):
    records = records or []
    nodes = [LevelNode(r[0]) for r in records]
    for node, r in zip(nodes, records):
        node.next, node.child = at(nodes, r[1]), at(nodes, r[2])
    for node in nodes:
        if node.next is not None:
            node.next.prev = node
    return (nodes[0] if nodes else None), nodes


def build_dlist(values):
    head, nodes = build_list(values, DListNode)
    for node, after in zip(nodes, nodes[1:]):
        after.prev = node
    return head, nodes


def build_quad(value):
    nodes = []

    def build(v):
        if v is None:
            return None
        node = QuadNode(True, False, *map(build, v)) if isinstance(v, list) else QuadNode(bool(v), True)
        nodes.append(node)
        return node

    return build(value), nodes


def build_nested(value):
    if not isinstance(value, list):
        return NestedInteger(value)
    nested = NestedInteger()
    for v in value:
        nested.add(build_nested(v))
    return nested


BUILDERS = {
    "ListNode": build_list, "TreeNode": build_tree, "nexttree": lambda v: build_tree(v, NextNode),
    "graph": build_graph, "narytree": lambda v: build_graph(v, NaryNode, "children"),
    "randomlist": build_random_list, "multilevel": build_multilevel, "quadtree": build_quad,
    "dlist": build_dlist, "treelist": lambda v: build_tree(v, TreeListNode),
}


def decode(value, vtype, case, name=None, most=None):
    """JSON test input -> the Python value the candidate's function receives. The nodes it builds
    are kept in `case`, by position under the argument's `name` when it has one."""
    if isinstance(vtype, tuple):
        return None if value is None else [decode(v, vtype[1], case) for v in value]
    if vtype in BUILDERS:
        if isinstance(value, str):
            return case.node(value)
        tail = None
        if vtype == "ListNode" and isinstance(value, dict):
            value, tail = value["values"], value["tailTo"]
        root, nodes = BUILDERS[vtype](value)
        case.keep(name, nodes)
        if tail is not None:
            nodes[-1].next = case.node(tail)  # kept first: the tail may link into this same list
        return root
    if vtype in GLOBALS:
        state = random.Random(value) if vtype == "rand7" else FileText(value) if vtype == "read4" else value
        case.globals[vtype] = Limit(state, most)
        return None
    if value is None:
        return None
    if vtype == "nested":
        return build_nested(value)
    if vtype == "employee":
        return Employee(*value)
    if vtype == "mountain":
        return MountainArray(value, most)
    if vtype == "master":
        return Master(value["secret"], value["guesses"])
    if vtype == "matrix":
        return BinaryMatrix(value, most)
    if vtype == "pages":
        return HtmlParser(value, most)
    if vtype == "reader":
        return ArrayReader(value, most)
    if vtype == "sea":
        return Sea(value, most)
    if vtype == "gridmaster":
        return GridMaster(value["grid"], value["start"], value["target"], most)
    if vtype == "robot":
        return Robot(value["grid"], value["row"], value["col"], most)
    if vtype == "readbuf":
        return ["\0"] * value
    if vtype == "formula":
        if value not in FORMULAS:
            raise CaseFailure(f"test data: there is no formula {value}", "internal")
        return CustomFunction(value)
    if vtype == "iterator":
        return Iterator(value)
    if vtype == "double" and isinstance(value, int) and not isinstance(value, bool):
        return float(value)
    return value


def fresh(node, inputs):
    """returnsCopy: `inputs` holds the ids of the nodes built for the arguments."""
    if inputs is not None and id(node) in inputs:
        raise ValueError("returned a node of the input; the answer must be new nodes")


def list_to_json(node, inputs=None):
    out = []
    while node is not None:
        if len(out) >= MAX_NODES:
            raise ValueError("the returned linked list has more than 1,000,000 nodes (is there a cycle?)")
        fresh(node, inputs)
        out.append(plain(node.val))
        node = node.next
    return out


def tree_to_json(root, inputs=None):
    if root is None:
        return []
    out, queue, front = [], [root], 0
    while front < len(queue):
        node = queue[front]
        front += 1
        if node is None:
            out.append(None)
            continue
        if len(queue) > 2 * MAX_NODES:
            raise ValueError("the returned tree has more than 1,000,000 nodes (is there a cycle?)")
        fresh(node, inputs)
        out.append(plain(node.val))
        queue.append(node.left)
        queue.append(node.right)
    while out and out[-1] is None:
        out.pop()
    return out


def records_to_json(root, field, inputs=None):
    """A graph or N-ary tree -> [val, [numbers of the linked nodes]] per node, numbered depth-first
    from the root in list order; a node met again keeps its first number."""
    if root is None:
        return []
    number, order, links, stack = {}, [], [], [root]
    while stack:
        node = stack.pop()
        if id(node) in number:
            continue
        if len(order) >= MAX_NODES:
            raise ValueError("the returned structure has more than 1,000,000 nodes")
        fresh(node, inputs)
        number[id(node)] = len(order)
        order.append(node)
        links.append(list(getattr(node, field) or ()))
        stack.extend(n for n in reversed(links[-1]) if n is not None)
    return [[plain(node.val), [None if n is None else number[id(n)] for n in linked]]
            for node, linked in zip(order, links)]


def random_list_to_json(head, inputs=None):
    nodes, index, node = [], {}, head
    while node is not None:
        if len(nodes) >= MAX_NODES:
            raise ValueError("the returned linked list has more than 1,000,000 nodes (is there a cycle?)")
        fresh(node, inputs)
        index[id(node)] = len(nodes)
        nodes.append(node)
        node = node.next
    out = []
    for i, node in enumerate(nodes):
        target = node.random
        if target is not None and id(target) not in index:
            raise ValueError(f"the random pointer of node {i} points outside the returned list")
        out.append([plain(node.val), None if target is None else index[id(target)]])
    return out


def next_levels(root, inputs=None):
    """A tree with next pointers -> each level's values, read along next from its leftmost node."""
    if root is None:
        return []
    firsts, level, count = [], [root], 0
    while level:
        count += len(level)
        if count > MAX_NODES:
            raise ValueError("the returned tree has more than 1,000,000 nodes (is there a cycle?)")
        for node in level:
            fresh(node, inputs)
        firsts.append(level[0])
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    out = []
    for node in firsts:
        values = []
        while node is not None:
            if len(values) >= count:
                raise ValueError("next pointers loop")
            values.append(plain(node.val))
            node = node.next
        out.append(values)
    return out


def multilevel_to_json(head, inputs=None):
    """-> [val, next, child] per node as positions, numbered depth-first, next before child; every
    prev must point back."""
    if head is None:
        return []
    number, order, stack = {}, [], [head]
    while stack:
        node = stack.pop()
        if id(node) in number:
            continue
        if len(order) >= MAX_NODES:
            raise ValueError("the returned list has more than 1,000,000 nodes")
        fresh(node, inputs)
        number[id(node)] = len(order)
        order.append(node)
        stack.extend(n for n in (node.child, node.next) if n is not None)
    if head.prev is not None:
        raise ValueError("the head's prev isn't null")
    for i, node in enumerate(order):
        if node.next is not None and node.next.prev is not node:
            raise ValueError(f"prev of the node after position {i} doesn't point back to it")
    position = lambda n: None if n is None else number[id(n)]
    return [[plain(node.val), position(node.next), position(node.child)] for node in order]


def chain_to_json(head, back, forward, inputs=None):
    """The values along `forward`; every node's `back` must point to the one before it, which also rules out a loop."""
    if head is None:
        return []
    if getattr(head, back) is not None:
        raise ValueError(f"the head's {back} isn't null")
    values, node = [], head
    while node is not None:
        if len(values) >= MAX_NODES:
            raise ValueError("the returned list has more than 1,000,000 nodes")
        fresh(node, inputs)
        values.append(plain(node.val))
        after = getattr(node, forward)
        if after is not None and getattr(after, back) is not node:
            raise ValueError(f"{back} of the node after position {len(values) - 1} doesn't point back to it")
        node = after
    return values


def quad_to_json(node, inputs=None):
    fresh(node, inputs)
    if node.is_leaf:
        return 1 if node.val else 0
    children = (node.top_left, node.top_right, node.bottom_left, node.bottom_right)
    if any(child is None for child in children):
        raise ValueError("an internal node is missing a child")
    return [quad_to_json(child, inputs) for child in children]


def nested_to_json(nested, inputs=None):
    if nested.is_integer():
        return plain(nested.get_integer())
    return [nested_to_json(item) for item in nested.get_list()]


# Kinds' answers: type -> encoder(value, the input's node ids for returnsCopy, else None).
ENCODERS = {
    "graph": lambda root, inputs: records_to_json(root, "neighbors", inputs),
    "narytree": lambda root, inputs: records_to_json(root, "children", inputs),
    "randomlist": random_list_to_json, "nexttree": next_levels, "multilevel": multilevel_to_json,
    "dlist": lambda head, inputs: chain_to_json(head, "prev", "next", inputs),
    "treelist": lambda head, inputs: chain_to_json(head, "left", "right", inputs),
    "quadtree": quad_to_json, "nested": nested_to_json,
    "employee": lambda e, inputs: [plain(e.id), plain(e.importance), plain(e.subordinates)],
    "master": lambda master, inputs: master._found,
    "robot": lambda robot, inputs: robot._done(),
}
NULL_IS_EMPTY = ("ListNode", "TreeNode", "graph", "narytree", "randomlist", "nexttree", "multilevel", "dlist", "treelist")


def plain(value):
    """Any reasonable Python value -> JSON-compatible data."""
    if value is None or isinstance(value, (bool, str)):
        return value
    if isinstance(value, int):
        return plain_int(value)
    if isinstance(value, float):
        if math.isfinite(value):
            return value
        return "NaN" if math.isnan(value) else ("Infinity" if value > 0 else "-Infinity")
    if isinstance(value, ListNode):
        return list_to_json(value)
    if isinstance(value, TreeNode):
        return tree_to_json(value)
    if isinstance(value, dict):
        return {str(k): plain(v) for k, v in value.items()}
    if isinstance(value, (list, tuple, set, frozenset)) or hasattr(value, "__iter__"):
        return [plain(v) for v in value]
    raise TypeError(f"returned a {type(value).__name__}, which can't be compared with the expected answer")


def plain_int(value):
    """Python ints have no size limit, but the runner reads 64-bit integers and doubles, and
    json.dumps refuses ints over 4300 digits (Python 3.11+). A huge int is a wrong answer, so
    send something that compares as one: a double while it fits, else a description."""
    if INT64_MIN <= value <= INT64_MAX:
        return value
    if value.bit_length() <= 1000:
        return float(value)
    return f"<an integer with {decimal_digits(value)} digits>"


def decimal_digits(value):
    """Without str(), which raises past 4300 digits."""
    value = abs(value)
    digits = int(value.bit_length() * 0.30102999566398120) + 1
    if 10 ** (digits - 1) > value:
        digits -= 1
    elif 10 ** digits <= value:
        digits += 1
    return digits


def encode(value, vtype, inputs=None):
    """The candidate's return value -> JSON, guided by the declared type. With `inputs` (returnsCopy),
    no node of the answer may be one built for the arguments."""
    if vtype == "void":
        return None
    if value is None:
        return [] if vtype in NULL_IS_EMPTY else None
    if isinstance(vtype, tuple) and not isinstance(value, (str, bytes, dict)) and hasattr(value, "__iter__"):
        return [encode(v, vtype[1], inputs) for v in value]
    if vtype == "ListNode" and hasattr(value, "next"):
        return list_to_json(value, inputs)
    if vtype == "TreeNode" and hasattr(value, "left"):
        return tree_to_json(value, inputs)
    if vtype in ENCODERS:
        return ENCODERS[vtype](value, inputs)
    return plain(value)


def kinds_used(signature):
    """The base types (inside any list<...>) a signature names."""
    if signature["kind"] == "function":
        f = signature["function"]
        params, returns = f["params"], [f["returns"]]
    else:
        d = signature["design"]
        params = d["constructor"] + [p for m in d["methods"] for p in m["params"]]
        returns = [m["returns"] for m in d["methods"]]
    found = set()
    for vtype in [p["type"] for p in params] + returns:
        vtype = parse_type(vtype)
        while isinstance(vtype, tuple):
            vtype = vtype[1]
        found.add(vtype)
    return found


# ---------------------------------------------------------------- errors

def project_path(filename):
    """A traceback's file as a path in the project, or None. The entry is compiled under its plain name;
    a module the project imports has an absolute one."""
    if not filename:
        return None
    if os.path.isabs(filename):
        # Remembered: a runaway recursion in another file has hundreds of thousands of frames.
        if filename not in RELATIVE_PATHS:
            try:
                relative = os.path.relpath(os.path.realpath(filename), os.path.realpath(os.getcwd()))
            except ValueError:
                # Windows: a file on another drive than the run's folder (the app on D:, its temp folder on C:) has no relative
                # path, and is never one of the project's files.
                relative = filename
            # Project paths use '/', and Windows' use '\\'.
            RELATIVE_PATHS[filename] = relative.replace(os.sep, "/")
        filename = RELATIVE_PATHS[filename]
    return filename if filename in PROJECT_FILES else None


def source_location(tb):
    """The deepest frame in any project file, as (file, line)."""
    location = None
    for frame in traceback.extract_tb(tb):
        path = project_path(frame.filename)
        if path is not None:
            location = (path, frame.lineno)
    return location


def syntax_error_file(exc):
    """The project file other than the entry that this SyntaxError is in, or None."""
    if not isinstance(exc, SyntaxError):
        return None
    path = project_path(exc.filename)
    return path if path != SOURCE_FILE else None


def describe(exc):
    text = str(exc)
    message = f"{type(exc).__name__}: {text}" if text else type(exc).__name__
    # A file that can't be imported: the import line says nothing about what is wrong.
    bad_file = syntax_error_file(exc)
    location = (bad_file, exc.lineno) if bad_file is not None else source_location(exc.__traceback__)
    if location is not None:
        path, line = location
        message += f" (line {line})" if path == SOURCE_FILE else f" ({path} line {line})"
    return message


def failure(exc, partial=None):
    kind = "memory" if isinstance(exc, MemoryError) else "exception"
    return CaseFailure(describe(exc), kind, partial)


def format_syntax_error(exc, path=None):
    place = f"{path} line" if path else "Line"
    message = f"{place} {exc.lineno}: {type(exc).__name__}: {exc.msg}"
    if exc.text:
        code = exc.text.rstrip("\n")
        stripped = code.lstrip()
        message += "\n    " + stripped
        if exc.offset:
            caret = max(exc.offset - 1 - (len(code) - len(stripped)), 0)
            message += "\n    " + " " * caret + "^"
    return message


# ---------------------------------------------------------------- running

class Emitter:
    def __init__(self, path):
        self.file = open(path, "a", encoding="utf-8")

    def emit(self, record):
        line = json.dumps(record, ensure_ascii=False, separators=(",", ":"), allow_nan=False)
        # A str can hold lone surrogates (print("\ud800"), surrogateescape'd bytes); UTF-8
        # can't, and the write would raise and end the whole run.
        self.file.write(SURROGATES.sub("�", line) + "\n")
        self.file.flush()


def is_passed(param):
    return param.get("passed", True) and parse_type(param["type"]) not in GLOBALS


def build_args(params, values, case):
    """One call's arguments. Those that aren't passed are built first (they install a global, or hold
    the nodes the others name), then the passed ones, each in order. Returns every parameter's value
    and the arguments to pass."""
    pairs = list(zip(params, values))
    built = [None] * len(pairs)
    for i in sorted(range(len(pairs)), key=lambda i: is_passed(pairs[i][0])):
        param, value = pairs[i]
        built[i] = decode(value, parse_type(param["type"]), case, param["name"], param.get("maxCalls"))
    return built, [value for value, (param, _) in zip(built, pairs) if is_passed(param)]


def call_function(fn, signature, raw_args, method_names):
    params = signature["params"]
    if len(raw_args) != len(params):
        raise CaseFailure(f"test has {len(raw_args)} arguments but the signature has {len(params)}", "internal")
    case = Case()
    values, args = build_args(params, raw_args, case)
    started = time.perf_counter()
    try:
        result = fn(*args)
    except BaseException as exc:  # noqa: BLE001 - SystemExit and friends are test failures too
        raise failure(case.misuse or exc) from None
    elapsed = time.perf_counter() - started
    if case.misuse is not None:
        raise failure(case.misuse)
    in_place = signature.get("inPlaceArgument")  # an index over all parameters, passed or not
    try:
        if in_place is not None:
            actual = encode(values[in_place], parse_type(params[in_place]["type"]))
        elif signature.get("returnsNode"):
            actual = case.reference(result, params)
        else:
            inputs = case.input_ids() if signature.get("returnsCopy") else None
            actual = encode(result, parse_type(signature["returns"]), inputs)
    except Exception as exc:  # noqa: BLE001
        raise CaseFailure(describe(exc)) from None
    return actual, elapsed


def read_text(buf, count):
    """What a method that fills a `readbuf` answers: the text in the first `count` places."""
    if isinstance(count, bool) or not isinstance(count, int) or not 0 <= count <= len(buf):
        raise ValueError(f"returned {count!r}, but the buffer holds {len(buf)} characters")
    text = "".join(buf[:count])
    if len(text) != count or "\0" in text:
        raise ValueError(f"returned {count}, but the first {count} places of the buffer were not all written")
    return text


def take(value, outputs, piped):
    """`{"from": k}` in a class test -> the output of call k, as it was encoded."""
    if not (isinstance(value, dict) and set(value) == {"from"}):
        return value
    k = value["from"]
    if not isinstance(k, int) or not 0 <= k < len(outputs):
        raise CaseFailure(f"test data: {json.dumps(value)} doesn't name an earlier call", "internal", outputs)
    piped.add(k)
    return outputs[k]


def call_design(cls, signature, raw_args, method_names):
    ops, op_args = raw_args
    methods = {m["name"]: m for m in signature["methods"]}
    outputs, piped, elapsed, instance = [], set(), 0.0, None
    case = Case()
    try:
        for step, (op, values) in enumerate(zip(ops, op_args)):
            buffers = []
            try:
                values = [take(v, outputs, piped) for v in values]
                # A call named after the class makes a new instance (codecs: serialize on one,
                # deserialize on another); later calls go to the newest.
                if step == 0 or op == signature.get("className"):
                    _, args = build_args(signature["constructor"], values, case)
                    started = time.perf_counter()
                    instance = cls(*args)
                    elapsed += time.perf_counter() - started
                    result, returns = None, "void"
                else:
                    spec = methods.get(op)
                    if spec is None:
                        raise CaseFailure(f"unknown operation {op!r} in the test", "internal", outputs)
                    built, args = build_args(spec["params"], values, case)
                    buffers = [b for b, p in zip(built, spec["params"]) if parse_type(p["type"]) == "readbuf"]
                    method = getattr(instance, method_names[op])
                    started = time.perf_counter()
                    result = method(*args)
                    elapsed += time.perf_counter() - started
                    returns = spec["returns"]
                if case.misuse is not None:
                    raise case.misuse
                outputs.append(read_text(buffers[0], result) if buffers else encode(result, parse_type(returns)))
            except CaseFailure:
                raise
            except BaseException as exc:  # noqa: BLE001
                failed = failure(case.misuse or exc, outputs)
                failed.message += f" [operation {step}: {op}]"
                raise failed from None
    finally:
        # A piped output differs between correct solutions, so it is never compared.
        for k in piped:
            outputs[k] = None
    return outputs, elapsed


def run(spec, emitter, start):
    PROJECT_FILES.update(spec.get("files") or [])
    capture = Capture(spec.get("outputLimit", 8192))
    sys.stdout = sys.stderr = capture
    try:
        with open(SOURCE_FILE, encoding="utf-8") as f:
            code = compile(f.read(), SOURCE_FILE, "exec")
    except SyntaxError as exc:
        emitter.emit({"event": "fatal", "kind": "compile", "message": format_syntax_error(exc)})
        return

    # `__name__` is not "__main__", so an `if __name__ == "__main__":` block of local
    # test code does not run.
    # A real module, so a dataclass with postponed annotations can find itself in sys.modules,
    # and `import solution` from another file gets this one instead of running it again.
    module = types.ModuleType("solution")
    sys.modules["solution"] = module
    namespace = module.__dict__
    namespace.update(ListNode=ListNode, TreeNode=TreeNode)
    exec(PRELUDE, namespace)
    # After the prelude, whose `from typing import *` has an Iterator of its own.
    namespace.update(PROVIDED[kind] for kind in kinds_used(spec["signature"]) if kind in PROVIDED)
    try:
        exec(code, namespace)
    except BaseException as exc:  # noqa: BLE001
        bad_file = syntax_error_file(exc)
        if bad_file is not None:
            emitter.emit({"event": "fatal", "kind": "compile", "message": format_syntax_error(exc, bad_file)})
        else:
            emitter.emit({"event": "fatal", "kind": "load", "message": describe(exc)})
        return
    load_output = capture.text() if start == 0 else ""

    signature = spec["signature"]
    name = spec["entry"]
    method_names = spec["methodNames"]
    target = namespace.get(name)
    if signature["kind"] == "function":
        details = signature["function"]
        if not callable(target):
            params = ", ".join(p["name"] for p in details["params"])
            emitter.emit({"event": "fatal", "kind": "compile",
                          "message": f"No function named {name} is defined. The tests call {name}({params}) "
                                     "at the top level of your code."})
            return
        runner = call_function
    else:
        details = signature["design"]
        if not isinstance(target, type):
            emitter.emit({"event": "fatal", "kind": "compile", "message": f"No class named {name} is defined."})
            return
        missing = [m for m in method_names.values() if not callable(getattr(target, m, None))]
        if missing:
            emitter.emit({"event": "fatal", "kind": "compile",
                          "message": f"Class {name} has no method named {', '.join(missing)}."})
            return
        runner = call_design

    tests = spec["tests"]
    for index in range(start, len(tests)):
        emitter.emit({"event": "start", "index": index})
        capture.reset()
        if load_output:
            capture.write(load_output)
            load_output = ""
        record = {"event": "case", "index": index}
        try:
            actual, elapsed = runner(target, details, tests[index], method_names)
            record.update(ok=True, actual=actual, ms=elapsed * 1000)
        except CaseFailure as failed:
            record.update(ok=False, error=failed.message, kind=failed.kind)
            if failed.partial is not None:
                record["actual"] = [plain(v) for v in failed.partial]
        record.update(stdout=capture.text(), truncated=capture.truncated)
        try:
            emitter.emit(record)
        except Exception as exc:  # noqa: BLE001 - a value that can't be written fails its test, not the run
            emitter.emit({"event": "case", "index": index, "ok": False, "kind": "exception",
                          "error": f"The returned value couldn't be reported: {describe(exc)}",
                          "stdout": record["stdout"], "truncated": record["truncated"]})
    emitter.emit({"event": "done"})


def main():
    spec_path, results_path, start = sys.argv[1], sys.argv[2], int(sys.argv[3])
    with open(spec_path, encoding="utf-8") as f:
        spec = json.load(f)
    emitter = Emitter(results_path)
    sys.setrecursionlimit(RECURSION_LIMIT)
    threading.stack_size(WORKER_STACK_BYTES)
    crash = []

    def work():
        try:
            run(spec, emitter, start)
        except BaseException:  # noqa: BLE001 - reported below as a harness failure
            crash.append(traceback.format_exc())

    worker = threading.Thread(target=work, name="opengrind-tests")
    worker.start()
    worker.join()
    if crash:
        emitter.emit({"event": "fatal", "kind": "internal", "message": crash[0][-2000:]})
    # Skip interpreter teardown: candidate threads or atexit hooks must not hold the run open.
    os._exit(0)


if __name__ == "__main__":
    main()
