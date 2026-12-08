"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def big_random(rng):
    x = rng.int(9_000, 10_000)
    k = rng.int(1, x)
    return {"x": x, "y": rng.int(1, 1_000_000), "k": k, "p": rng.int(0, 100)}


def big_fixed(rng):
    return {"x": 10_000, "y": 999_999, "k": 9_999, "p": 99}
