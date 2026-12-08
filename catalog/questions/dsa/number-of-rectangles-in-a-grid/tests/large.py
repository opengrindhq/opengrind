# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_grid(rng):
    return {"rows": rng.int(1, 10_000), "cols": rng.int(1, 10_000)}


def big_random(rng):
    return {"rows": rng.int(5_000, 10_000), "cols": rng.int(5_000, 10_000)}


def full_grid(rng):
    # Both sides at the limit: the largest possible answer.
    return {"rows": 10_000, "cols": 10_000}


def tall_grid(rng):
    # Full height, and a random width kept away from the ends so it never repeats another test.
    return {"rows": 10_000, "cols": rng.int(3, 9_998)}
