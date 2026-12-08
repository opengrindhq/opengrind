# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_pair(rng):
    return {"a": rng.int(1, 1_000_000_000), "b": rng.int(1, 1_000_000_000)}


def near_limit_pair(rng):
    return {"a": rng.int(999_990_000, 1_000_000_000), "b": rng.int(999_990_000, 1_000_000_000)}
