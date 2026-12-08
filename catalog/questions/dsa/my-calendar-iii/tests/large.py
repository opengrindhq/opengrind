"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CALLS = 400
LIMIT = 10**9


def random_spans(rng):
    # Short spans in a narrow window, so many of them overlap.
    inputs = [[]]
    for _ in range(CALLS):
        start = rng.int(0, 10**6)
        inputs.append([start, start + rng.int(1, 10**5)])
    return {"calls": ["MyCalendarThree"] + ["book"] * CALLS, "inputs": inputs}


def nested_spans(rng):
    # Every span covers the moment 500,000,000, so the answer climbs to 400 in the shuffled order.
    spans = [[500_000_000 - i, 500_000_001 + i] for i in range(CALLS)]
    rng.shuffle(spans)
    return {"calls": ["MyCalendarThree"] + ["book"] * CALLS, "inputs": [[]] + spans}


def full_range_spans(rng):
    # Spans anywhere in the allowed range, from the first moment to the last.
    inputs = [[]]
    for _ in range(CALLS):
        start = rng.int(0, LIMIT - 2)
        inputs.append([start, rng.int(start + 1, LIMIT)])
    return {"calls": ["MyCalendarThree"] + ["book"] * CALLS, "inputs": inputs}
