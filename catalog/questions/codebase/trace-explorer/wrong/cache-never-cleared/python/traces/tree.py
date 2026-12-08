"""Every span seen so far, linked to its parent.

Services write their own log files and ship them on their own schedule, so the files arrive in
no particular order. A child span often shows up before its parent: in an earlier file, or
earlier in the same one, since a span is written when it ends. Such a child waits under its
parent's id and is attached when the parent arrives. A span whose parent never arrives is not
part of its trace: the answers only follow links down from a trace's root.

Each span is linked once, when it arrives, and reaches its root once, so a log costs the spans
it holds plus the waiting spans it brings in, never the spans that came before.
"""
from collections import namedtuple

# A span met on a walk down a trace, and how many calls below the root it is.
Step = namedtuple("Step", "span depth")


class SpanTree:
    def __init__(self):
        self.count = 0
        self.roots = {}  # trace -> its root span
        # (trace, span id) -> the spans it called, in the order they arrived. A child is listed
        # here as soon as it arrives, so it is waiting until its parent is linked to the root.
        self.children = {}
        self.linked = set()  # keys of the spans linked to their trace's root
        # service -> {trace -> milliseconds spent there}, over the linked spans
        self.spent = {}

    def add(self, spans):
        """Takes the spans of one log file."""
        for span in spans:
            self.count += 1
            if span.is_root:
                if span.trace not in self.roots:
                    self.roots[span.trace] = span
                    self._link(span)
                continue
            self.children.setdefault(span.parent_key, []).append(span)
            if span.parent_key in self.linked:
                self._link(span)

    def _link(self, span):
        """Links a span to its root, with every span waiting below it."""
        stack = [span]
        while stack:
            span = stack.pop()
            if span.key in self.linked:
                continue
            self.linked.add(span.key)
            in_service = self.spent.setdefault(span.service, {})
            in_service[span.trace] = in_service.get(span.trace, 0) + span.duration
            stack.extend(self.children.get(span.key, ()))

    def root(self, trace):
        return self.roots.get(trace)

    def children_of(self, span):
        return self.children.get(span.key, [])

    def traces(self):
        """The ids of the traces whose root has arrived."""
        return list(self.roots)

    def time_by_trace(self, service):
        """{trace: milliseconds} for the traces that reached the service."""
        return self.spent.get(service, {})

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
        return self.count
