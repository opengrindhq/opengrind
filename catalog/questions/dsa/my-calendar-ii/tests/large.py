"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 1000


def _calendar(events):
    return {"calls": ["MyCalendarTwo"] + ["book"] * len(events), "inputs": [[]] + [[s, e] for s, e in events]}


def random_spans(rng):
    events = []
    for _ in range(CALLS):
        start = rng.int(0, 900_000_000)
        events.append((start, start + rng.int(1, 100_000_000)))
    return _calendar(events)


def short_clusters(rng):
    events = []
    for _ in range(CALLS):
        start = rng.int(999_000_000, 999_999_000)
        events.append((start, start + rng.int(1, 1000)))
    return _calendar(events)
