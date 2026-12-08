"""One span: one timed step of one request, in one service.

A request that passes through several services leaves one span per step. All the spans of a
request share its trace id. Each span names the span that called it, its parent; the first
step of a request has no parent and is the root of the trace.
"""
from dataclasses import dataclass

from traces.timefmt import format_duration, format_time

# What a log writes in the parent field of a root span.
NO_PARENT = "-"


@dataclass(frozen=True)
class Span:
    trace: str
    id: str
    parent: str
    service: str
    start: int  # milliseconds since midnight
    end: int  # milliseconds since midnight
    ok: bool

    @property
    def duration(self):
        """How long the step took, in milliseconds."""
        return self.end - self.start

    @property
    def is_root(self):
        return self.parent == NO_PARENT

    @property
    def key(self):
        """Span ids are only unique inside one trace, so a span is found by both."""
        return (self.trace, self.id)

    @property
    def parent_key(self):
        return (self.trace, self.parent)

    def __str__(self):
        status = "ok" if self.ok else "error"
        return f"{self.service} [{self.id}] {format_time(self.start)} +{format_duration(self.duration)} {status}"
