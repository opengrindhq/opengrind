"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _random_pairs(rng, n, count):
    pairs = set()
    while len(pairs) < count:
        u = rng.int(0, n - 2)
        v = rng.int(u + 1, n - 1)
        pairs.add((u, v))
    return sorted(pairs)


def random_graph(rng):
    n = 3000
    edges = [[u, v, rng.int(0, 10000)] for u, v in _random_pairs(rng, n, 10000)]
    return {"edges": edges, "max_moves": rng.int(100000, 1000000), "n": n}


def dense_graph(rng):
    n = 150
    edges = [[u, v, rng.int(0, 10000)] for u, v in _random_pairs(rng, n, 10000)]
    return {"edges": edges, "max_moves": rng.int(10000, 200000), "n": n}


def long_chain(rng):
    n = 3000
    edges = [[i, i + 1, rng.int(9990, 10000)] for i in range(n - 1)]
    return {"edges": edges, "max_moves": 1_000_000_000, "n": n}
