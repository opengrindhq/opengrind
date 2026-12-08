"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def medium_random(rng):
    n = 2_000
    pairs = []
    for _ in range(1_000):
        a = rng.int(1, n)
        b = rng.int(1, n)
        while b == a:
            b = rng.int(1, n)
        pairs.append([a, b])
    return {"n": n, "conflicting_pairs": pairs}


def value_limits_big(rng):
    # One pair holds the first and last numbers of the row, the rest are random.
    n = 100_000
    pairs = [[1, n], [2, n - 1]]
    for _ in range(2_000):
        a = rng.int(1, n)
        b = rng.int(1, n)
        while b == a:
            b = rng.int(1, n)
        pairs.append([a, b])
    return {"n": n, "conflicting_pairs": pairs}


def max_random(rng):
    # The largest list the limits allow: 2 * n random pairs.
    n = 100_000
    pairs = []
    for _ in range(2 * n):
        a = rng.int(1, n)
        b = rng.int(1, n)
        while b == a:
            b = rng.int(1, n)
        pairs.append([a, b])
    return {"n": n, "conflicting_pairs": pairs}


def chain_large(rng):
    # Each pair joins two neighbouring numbers.
    n = 100_000
    return {"n": n, "conflicting_pairs": [[i, i + 1] for i in range(1, n)]}
