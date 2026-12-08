"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def _fit(values, k):
    # The total must be divisible by k: the last value takes whatever remainder is missing.
    values[-1] = (-sum(values[:-1])) % k
    return values


def random_tree(rng):
    k = 6
    values = _fit([rng.int(0, 10**9) for _ in range(N)], k)
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"n": N, "edges": edges, "values": values, "k": k}


def deep_path(rng):
    k = 7
    values = _fit([rng.int(0, 10**9) for _ in range(N)], k)
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"n": N, "edges": edges, "values": values, "k": k}


def zero_star(rng):
    edges = [[0, i] for i in range(1, N)]
    return {"n": N, "edges": edges, "values": [0] * N, "k": 10**9}
