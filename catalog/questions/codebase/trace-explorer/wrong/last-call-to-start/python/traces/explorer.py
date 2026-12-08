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
        # service -> every request that reached it, slowest first. A new log can change any
        # request's time, so the whole cache goes when one arrives.
        self.ranked = {}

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
        """The ids of the k requests that spent the most time in a service, slowest first.
        Requests that spent the same time come in order of their ids."""
        ranked = self.ranked.get(service)
        if ranked is None:
            ranked = self.ranked[service] = queries.ranked_by_time(self.tree, service)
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
