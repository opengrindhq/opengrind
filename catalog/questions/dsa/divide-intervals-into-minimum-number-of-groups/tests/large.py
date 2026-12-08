"""Generators for large tests."""

N = 100_000


def large_all_overlapping(rng):
    return {"intervals": [[rng.int(1, 500_000), rng.int(500_000, 1_000_000)] for _ in range(N)]}


def large_disjoint(rng):
    return {"intervals": [[2 * i + 1, 2 * i + 2] for i in range(N)]}


def large_random(rng):
    intervals = []
    for _ in range(N):
        a = rng.int(1, 999_900)
        b = a + rng.int(0, 100)
        intervals.append([a, b])
    return {"intervals": intervals}
