# Seeded generators for the large tests. Each takes the harness rng and returns the arguments by name.


def random_pair(rng):
    return {"a": rng.int(-1000000000, 1000000000), "b": rng.int(-1000000000, 1000000000)}


def extreme_pair(rng):
    # One number near the lowest limit and one near the highest.
    return {"a": rng.int(-1000000000, -999999000), "b": rng.int(999000000, 1000000000)}
