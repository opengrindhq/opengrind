"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_events(rng):
    events = []
    for _ in range(N):
        start = rng.int(1, 1_000_000_000 - 10_000_000)
        events.append([start, start + rng.int(0, 10_000_000), rng.int(1, 1_000_000)])
    return {"events": events}


def dense_events(rng):
    # Every event falls in the first 10,000 time units, so most pairs clash.
    events = []
    for _ in range(N):
        start = rng.int(1, 5_000)
        events.append([start, start + rng.int(0, 5_000), rng.int(1, 1_000_000)])
    return {"events": events}


def big_values(rng):
    # Every value is at the limit and the times are spread over the whole range.
    events = []
    for _ in range(N):
        start = rng.int(1, 1_000_000_000 - 10)
        events.append([start, start + rng.int(0, 10), 1_000_000])
    return {"events": events}
