"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_case(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "m": rng.int(1, 40), "k": rng.int(2_000, 6_000)}


def few_values(rng):
    # Only ten different values, so a window of 10,000 almost always holds all ten.
    return {"nums": [rng.int(1, 10) for _ in range(N)], "m": 10, "k": 10_000}


def near_limit_sums(rng):
    # Seven different values, all close to 10^9, and the window is the whole array.
    return {"nums": [1_000_000_000 - i % 7 for i in range(N)], "m": 7, "k": N}
