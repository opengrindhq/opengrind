"""TraceExplorer: what on-call uses to ask about requests.

Feed it log files with add_log, in the order they arrive, then ask:

    explorer = TraceExplorer()
    explorer.add_log(open("payments-0930.log").read())
    explorer.critical_path("r1")        # 'gateway>payments>card-check'
    explorer.error_origin("r1")         # 'card-check'
    explorer.slowest("payments", 10)    # ['r7', 'r1', ...]
"""
from traces import queries
from traces.reader import read_spans
from traces.tree import SpanTree


class TraceExplorer:
    def __init__(self):
        self.tree = SpanTree()
        self.logs = 0
        self.ranked = {}  # service -> every request that reached it, slowest first

    def add_log(self, text):
        """Takes the whole text of one log file."""
        self.tree.add(read_spans(text))
        self.logs += 1
        self.ranked.clear()

    def critical_path(self, trace):
        return queries.critical_path(self.tree, trace)

    def error_origin(self, trace):
        return queries.error_origin(self.tree, trace)

    def slowest(self, service, k):
        ranked = self.ranked.get(service)
        if ranked is None:
            ranked = self.ranked[service] = queries.slowest(self.tree, service, len(self.tree))
        return ranked[:k]

    def describe(self, trace):
        """The trace as an indented outline, one span per line, for reading in a terminal."""
        return "\n".join("  " * step.depth + str(step.span) for step in self.tree.walk(trace))

    def stats(self):
        return {
            "logs": self.logs,
            "spans": len(self.tree),
            "traces": len(self.tree.traces()),
        }
