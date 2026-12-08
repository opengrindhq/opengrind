"""Every span seen so far, linked to its parent.

Services write their own log files and ship them on their own schedule, so the files arrive in
no particular order. A child span often shows up before its parent: in an earlier file, or
earlier in the same one, since a span is written when it ends. Such a child waits under its
parent's id and is attached when the parent arrives. A span whose parent never arrives is not
part of its trace: the answers only follow links down from a trace's root.
"""
from collections import namedtuple

# A span met on a walk down a trace, and how many calls below the root it is.
Step = namedtuple("Step", "span depth")


class SpanTree:
    def __init__(self):
        self.spans = []  # every span, in the order it arrived
        self.by_key = {}  # (trace, span id) -> span
        self.roots = {}  # trace -> its root span
        self.children = {}  # (trace, span id) -> the spans it called, in the order they arrived
        self.waiting = {}  # (trace, parent id) -> spans whose parent hasn't arrived yet

    def add(self, spans):
        """Takes the spans of one log file."""
        self.spans.extend(spans)
        self.link()

    def link(self):
        self.by_key = {}
        self.roots = {}
        self.children = {}
        self.waiting = {}
        for span in self.spans:
            self.by_key[span.key] = span
            if span.is_root:
                self.roots.setdefault(span.trace, span)
        for span in self.spans:
            if span.is_root:
                continue
            if span.parent_key in self.by_key:
                self.children.setdefault(span.parent_key, []).append(span)
            else:
                self.waiting.setdefault(span.parent_key, []).append(span)

    def root(self, trace):
        return self.roots.get(trace)

    def children_of(self, span):
        return self.children.get(span.key, [])

    def traces(self):
        """The ids of the traces whose root has arrived."""
        return list(self.roots)

    def walk(self, trace):
        """A Step for every span of the trace, each parent before its children."""
        root = self.roots.get(trace)
        if root is None:
            return []
        steps = []
        stack = [Step(root, 0)]
        while stack:
            step = stack.pop()
            steps.append(step)
            for child in reversed(self.children_of(step.span)):
                stack.append(Step(child, step.depth + 1))
        return steps

    def __len__(self):
        return len(self.spans)
