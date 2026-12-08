"""Generators for the speed-up phase's scale tests. Each takes the seeded `rng` (catalog/schema/rng.py)
and returns the calls and inputs of one test. Expected outputs come from running the reference, never
from here.

Requests look like a small shop's: a gateway calls a few services, which call a few more. A span is
written to its service's log when it ends, so children usually come before their parents, and the
day's spans are cut into log files in the order they ended. A few lines are lost, so some spans
never meet their parent and some requests never get a root.
"""

CALLS = {
    "gateway": ["accounts", "search", "orders", "payments", "notify"],
    "search": ["index", "ranker"],
    "orders": ["stock", "prices"],
    "payments": ["card-check", "fraud"],
    "notify": ["email"],
}
DAY_MS = 24 * 60 * 60 * 1000


def clock(ms):
    hours, rest = divmod(ms, 3_600_000)
    minutes, rest = divmod(rest, 60_000)
    seconds, millis = divmod(rest, 1000)
    return f"{hours:02d}:{minutes:02d}:{seconds:02d}.{millis:03d}"


def request(rng, trace, start):
    """The spans of one request, as (end, line), the root last."""
    spans = []

    def step(service, parent, begin, length, depth):
        span_id = f"s{len(spans) + 1}"
        index = len(spans)
        spans.append(None)
        failed = False
        callees = CALLS.get(service, []) if depth < 3 and length >= 6 else []
        picks = rng.sample(callees, rng.int(1 if depth == 0 else 0, min(3, len(callees)))) if callees else []
        for callee in picks:
            offset = rng.int(1, length // 3)
            room = length - offset - 1
            child_failed = step(callee, span_id, begin + offset, rng.int(1, room), depth + 1)
            failed = failed or (child_failed and rng.int(1, 10) <= 7)
        if not picks:
            failed = rng.int(1, 40) == 1
        end = begin + length
        status = "error" if failed else "ok"
        spans[index] = (end, f"{trace} {span_id} {parent} {service} {clock(begin)} {clock(end)} {status}")
        return failed

    step("gateway", "-", start, rng.int(20, 900), 0)
    return spans


def day(rng, requests):
    """Every line of a day of `requests` requests, in the order they ended, with a few lost."""
    starts = sorted(rng.int(0, DAY_MS - 2000) for _ in range(requests))
    lines = []
    for i, start in enumerate(starts):
        for end, line in request(rng, f"r{i + 1}", start):
            if rng.int(1, 400) != 1:
                lines.append((end, line))
    lines.sort(key=lambda pair: pair[0])
    return [line for _, line in lines]


def cut(rng, lines, files):
    """The lines as `files` log texts. Neighbouring files sometimes arrive the other way round."""
    size = len(lines) / files
    texts = ["".join(line + "\n" for line in lines[round(i * size):round((i + 1) * size)]) for i in range(files)]
    for i in range(files - 1):
        if rng.int(1, 4) == 1:
            texts[i], texts[i + 1] = texts[i + 1], texts[i]
    return texts


def picked(rng, count, requests):
    return [f"r{rng.int(1, requests)}" for _ in range(count)]


def checks(rng, requests):
    """A few questions of every kind, after the load."""
    out = []
    for trace in picked(rng, 2, requests):
        out += [("critical_path", [trace]), ("error_origin", [trace])]
    out += [("slowest", ["payments", 5]), ("slowest", ["gateway", 5]), ("slowest", ["stock", 3])]
    return out


def build(texts, questions):
    calls = ["TraceExplorer"] + ["add_log"] * len(texts) + [name for name, _ in questions]
    inputs = [[]] + [[text] for text in texts] + [args for _, args in questions]
    return {"calls": calls, "inputs": inputs}


def many_logs(rng):
    """A day that arrives as many small logs, then a few questions."""
    requests = 7000
    return build(cut(rng, day(rng, requests), 8000), checks(rng, requests))


def many_questions(rng):
    """A day in 200 logs, then 20,000 questions about the slowest requests."""
    requests = 8000
    texts = cut(rng, day(rng, requests), 200)
    services = ["gateway", "gateway", "payments", "orders", "search", "stock", "card-check", "notify"]
    load = [("slowest", [services[rng.int(0, len(services) - 1)], rng.int(1, 5)]) for _ in range(20000 - 7)]
    return build(texts, load + checks(rng, requests))

