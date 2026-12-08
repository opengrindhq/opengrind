"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_kids(rng):
    return {"candies": [rng.int(1, 100) for _ in range(100)], "extra_candies": rng.int(1, 50)}


def all_top(rng):
    # Every kid at the top count and the most spare candies: every kid is true.
    return {"candies": [100] * 100, "extra_candies": 50}


def small_kids(rng):
    n = rng.int(2, 10)
    return {"candies": [rng.int(1, 100) for _ in range(n)], "extra_candies": rng.int(1, 50)}
