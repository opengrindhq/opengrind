"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_full(rng):
    # A hundred and fifty numbers across the full range, with a random target and a random limit.
    return {"nums": [rng.int(0, 12) for _ in range(150)], "k": rng.int(-1000, 1000), "limit": rng.int(1, 5000)}


def small_values(rng):
    # Mostly small numbers, so many products stay under the limit and the target sums are close together.
    return {"nums": [rng.int(0, 3) for _ in range(150)], "k": rng.int(-30, 30), "limit": 5000}


def twelves(rng):
    # Every number at the top of its range: products pass the limit after two numbers.
    return {"nums": [12] * 150, "k": 0, "limit": 5000}
