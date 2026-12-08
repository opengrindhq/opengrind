"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    s = "".join("|" if rng.int(0, 1) == 0 else "*" for _ in range(N))
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        queries.append([l, rng.int(l, N - 1)])
    return {"s": s, "queries": queries}


def sparse_candles(rng):
    # Mostly plates, with about twenty candles, so the stretches between candles are long.
    row = ["*"] * N
    for _ in range(20):
        row[rng.int(0, N - 1)] = "|"
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        queries.append([l, rng.int(l, N - 1)])
    return {"s": "".join(row), "queries": queries}


def all_candles(rng):
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        queries.append([l, rng.int(l, N - 1)])
    return {"s": "|" * N, "queries": queries}
