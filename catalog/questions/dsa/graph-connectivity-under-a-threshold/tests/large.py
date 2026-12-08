"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
Q = 100_000


def random_pairs(rng):
    queries = []
    for _ in range(Q):
        a = rng.int(1, N)
        b = rng.int(1, N - 1)
        if b >= a:
            b += 1
        queries.append([a, b])
    return {"n": N, "threshold": rng.int(0, 30), "queries": queries}


def half_threshold(rng):
    queries = []
    for _ in range(Q):
        a = rng.int(1, N)
        b = rng.int(1, N - 1)
        if b >= a:
            b += 1
        queries.append([a, b])
    return {"n": N, "threshold": N // 2 - 1, "queries": queries}


def threshold_at_n(rng):
    queries = []
    for _ in range(Q):
        a = rng.int(1, N)
        b = rng.int(1, N - 1)
        if b >= a:
            b += 1
        queries.append([a, b])
    return {"n": N, "threshold": N, "queries": queries}
