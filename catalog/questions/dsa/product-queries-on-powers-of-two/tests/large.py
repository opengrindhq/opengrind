"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _powers_count(n):
    return sum(1 for i in range(30) if (n >> i) & 1)


def random_queries(rng):
    n = rng.int(1, 1000000000)
    count = _powers_count(n)
    queries = []
    for _ in range(100000):
        left = rng.int(0, count - 1)
        queries.append([left, rng.int(left, count - 1)])
    return {"n": n, "queries": queries}


def long_queries(rng):
    # 2^29 - 1 has 29 powers, so the ranges can run from the start to near the end.
    queries = []
    for _ in range(100000):
        left = rng.int(0, 14)
        queries.append([left, rng.int(left, 28)])
    return {"n": 536870911, "queries": queries}


def limit_queries(rng):
    # 10^9 has 13 powers, so every query is a short run of a few values.
    queries = []
    for _ in range(100000):
        left = rng.int(0, 12)
        queries.append([left, rng.int(left, 12)])
    return {"n": 1000000000, "queries": queries}
