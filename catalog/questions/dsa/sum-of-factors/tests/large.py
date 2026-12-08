# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_list(rng):
    return {"nums": [rng.int(1, 100000) for _ in range(100)]}


def near_limit(rng):
    return {"nums": [rng.int(99000, 100000) for _ in range(100)]}


def max_values(rng):
    return {"nums": [100000] * 100}
