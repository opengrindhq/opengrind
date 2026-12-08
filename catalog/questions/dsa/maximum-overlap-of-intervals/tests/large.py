"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_intervals(rng):
    entries = []
    exits = []
    for _ in range(N):
        a = rng.int(0, 100_000)
        b = rng.int(0, 100_000)
        entries.append(min(a, b))
        exits.append(max(a, b))
    return {"entries": entries, "exits": exits}


def short_intervals(rng):
    # Short intervals spread over the whole range.
    entries = []
    exits = []
    for _ in range(N):
        start = rng.int(0, 99_990)
        entries.append(start)
        exits.append(start + rng.int(0, 10))
    return {"entries": entries, "exits": exits}


def full_span(rng):
    # Every interval covers the whole range: the largest possible overlap at every point.
    return {"entries": [0] * N, "exits": [100_000] * N}
