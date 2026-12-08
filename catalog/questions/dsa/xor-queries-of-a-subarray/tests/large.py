"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000
Q = 30_000


def _ranges(rng, n):
    out = []
    for _ in range(Q):
        left = rng.int(0, n - 1)
        out.append([left, rng.int(left, n - 1)])
    return out


def random_big(rng):
    return {"arr": [rng.int(1, 10**9) for _ in range(N)], "queries": _ranges(rng, N)}


def all_equal_big(rng):
    return {"arr": [10**9] * N, "queries": _ranges(rng, N)}


def ones_full_range(rng):
    return {"arr": [1] * N, "queries": [[0, N - 1] for _ in range(Q)]}
