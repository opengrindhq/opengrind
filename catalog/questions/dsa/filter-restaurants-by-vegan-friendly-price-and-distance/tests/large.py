"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def mixed_random(rng):
    ids = rng.sample(range(1, 100_001), N)
    rows = [[i, rng.int(1, 100_000), rng.int(0, 1), rng.int(1, 100_000), rng.int(1, 100_000)] for i in ids]
    return {
        "restaurants": rows,
        "vegan_friendly": rng.int(0, 1),
        "max_price": rng.int(1, 100_000),
        "max_distance": rng.int(1, 100_000),
    }


def all_pass(rng):
    ids = rng.sample(range(1, 100_001), N)
    rows = [[i, 100_000, rng.int(0, 1), rng.int(1, 100_000), rng.int(1, 100_000)] for i in ids]
    return {"restaurants": rows, "vegan_friendly": 0, "max_price": 100_000, "max_distance": 100_000}


def few_ratings(rng):
    ids = rng.sample(range(1, 100_001), N)
    rows = [[i, rng.int(1, 5), rng.int(0, 1), rng.int(1, 100_000), rng.int(1, 100_000)] for i in ids]
    return {"restaurants": rows, "vegan_friendly": 1, "max_price": 100_000, "max_distance": 60_000}
