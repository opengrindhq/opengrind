"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 1000
STEP = 1_000_000


def _calendar(bookings):
    return {"calls": ["MyCalendar"] + ["book"] * len(bookings), "inputs": [[]] + [[s, e] for s, e in bookings]}


def large_tiling(rng):
    # Blocks of one million, each ending where the next begins, booked in a shuffled order.
    order = list(range(CALLS))
    rng.shuffle(order)
    return _calendar([[k * STEP, (k + 1) * STEP] for k in order])


def large_random(rng):
    bookings = []
    for _ in range(CALLS):
        start = rng.int(0, 999_999_000)
        bookings.append([start, start + rng.int(1, 1_000_000)])
    return _calendar(bookings)


def large_clustered(rng):
    bookings = []
    for _ in range(CALLS):
        start = rng.int(0, 3_000)
        bookings.append([start, start + rng.int(1, 5)])
    return _calendar(bookings)
