"""Turns the text of one log file into spans.

Each line is one span, its fields split by spaces:

    trace span parent service start end status

for example

    r1 s2 s1 payments 09:30:00.030 09:30:00.075 ok

The parent of a root span is written as '-'. The status is 'ok' or 'error'. Blank lines are
skipped, and a line may end in \\r\\n when the log was written on another system.
"""
from traces.span import Span
from traces.timefmt import parse_time

FIELDS = ("trace", "span", "parent", "service", "start", "end", "status")
STATUSES = {"ok": True, "error": False}


class LogFormatError(ValueError):
    def __init__(self, number, line, problem):
        super().__init__(f"line {number}: {problem}: {line!r}")
        self.number = number


def read_spans(text):
    """The spans of one log file, in the order they were written."""
    spans = []
    number = 0
    pos = 0
    while True:
        cut = text.find("\n", pos)
        if cut < 0:
            if pos >= len(text):
                break
            cut = len(text)
        number += 1
        line = text[pos:cut].strip()
        pos = cut + 1
        if line:
            spans.append(parse_line(line, number))
    return spans


def parse_line(line, number=1):
    fields = line.split()
    if len(fields) != len(FIELDS):
        raise LogFormatError(number, line, f"expected {len(FIELDS)} fields, found {len(fields)}")
    trace, span_id, parent, service, start, end, status = fields
    if status not in STATUSES:
        raise LogFormatError(number, line, f"unknown status {status!r}")
    try:
        started, ended = parse_time(start), parse_time(end)
    except ValueError as e:
        raise LogFormatError(number, line, str(e)) from None
    return Span(trace, span_id, parent, service, started, ended, STATUSES[status])
