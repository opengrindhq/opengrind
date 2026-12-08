"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100_000
MAX = 10_000_000


def random_spans(rng):
    intervals = []
    for _ in range(M):
        left = rng.int(1, MAX - 1000)
        intervals.append([left, left + rng.int(0, 1000)])
    queries = [rng.int(1, MAX) for _ in range(M)]
    return {"intervals": intervals, "queries": queries}


def nested_spans(rng):
    # Every interval contains the centre, and the smallest ones sit right on it.
    center = 5_000_000
    intervals = [[center - k, center + k] for k in range(M)]
    queries = [rng.int(center - 150_000, center + 150_000) for _ in range(M)]
    return {"intervals": intervals, "queries": queries}


def sparse_spans(rng):
    # Short intervals spread across the range, so many queries fall in a gap.
    intervals = []
    for i in range(M):
        left = 100 * i + 1
        intervals.append([left, left + rng.int(0, 99)])
    queries = [rng.int(1, MAX) for _ in range(M)]
    return {"intervals": intervals, "queries": queries}
