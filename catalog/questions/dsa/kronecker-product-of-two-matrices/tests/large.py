"""Generators for the large and random tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_small(rng):
    n, m, p, q = rng.int(1, 4), rng.int(1, 4), rng.int(1, 4), rng.int(1, 4)
    a = [[rng.int(-9, 9) for _ in range(m)] for _ in range(n)]
    b = [[rng.int(-9, 9) for _ in range(q)] for _ in range(p)]
    return {"a": a, "b": b}


def big_random(rng):
    a = [[rng.int(-1000, 1000) for _ in range(20)] for _ in range(20)]
    b = [[rng.int(-1000, 1000) for _ in range(20)] for _ in range(20)]
    return {"a": a, "b": b}


def big_limits(rng):
    # Every entry at the limits: the largest products, all equal in each matrix.
    a = [[1000] * 20 for _ in range(20)]
    b = [[-1000] * 20 for _ in range(20)]
    return {"a": a, "b": b}


def tall_thin(rng):
    a = [[rng.int(-1000, 1000)] for _ in range(20)]
    b = [[rng.int(-1000, 1000) for _ in range(20)]]
    return {"a": a, "b": b}
