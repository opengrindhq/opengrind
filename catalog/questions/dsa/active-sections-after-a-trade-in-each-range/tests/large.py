"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
Q = 100_000


def _query(rng):
    l = rng.int(0, N - 1)
    return [l, rng.int(l, N - 1)]


def random_bits(rng):
    s = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    return {"s": s, "queries": [_query(rng) for _ in range(Q)]}


def sparse_blocks(rng):
    # Short blocks of ones separated by zero runs of varying length.
    parts = []
    total = 0
    while total < N:
        ones = rng.int(1, 3)
        zeros = rng.int(1, 40)
        parts.append("1" * ones + "0" * zeros)
        total += ones + zeros
    s = "".join(parts)[:N]
    return {"s": s, "queries": [_query(rng) for _ in range(Q)]}


def full_range_queries(rng):
    s = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    queries = [[0, N - 1], [0, N - 2], [1, N - 1]] + [_query(rng) for _ in range(2_000)]
    return {"s": s, "queries": queries}


def all_zeros_large(rng):
    return {"s": "0" * N, "queries": [_query(rng) for _ in range(Q)]}
