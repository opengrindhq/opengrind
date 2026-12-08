"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 1_000_000) for _ in range(N)], "k": 100_000}


def all_zero(rng):
    # One increment per number is exactly enough to lift every zero to 1, so the product is 1.
    return {"nums": [0] * N, "k": 100_000}


def small_values(rng):
    return {"nums": [rng.int(0, 9) for _ in range(N)], "k": 100_000}
