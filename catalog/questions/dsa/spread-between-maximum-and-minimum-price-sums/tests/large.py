"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    price = [rng.int(1, 100000) for _ in range(N)]
    return {"n": N, "edges": edges, "price": price}


def deep_path(rng):
    edges = [[i - 1, i] for i in range(1, N)]
    price = [rng.int(1, 100000) for _ in range(N)]
    return {"n": N, "edges": edges, "price": price}


def max_prices_star(rng):
    edges = [[0, i] for i in range(1, N)]
    price = [100000] * N
    return {"n": N, "edges": edges, "price": price}
