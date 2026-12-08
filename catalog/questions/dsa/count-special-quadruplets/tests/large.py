"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_values(rng):
    # 50 numbers spread over the full range from 1 to 100.
    return {"nums": [rng.int(1, 100) for _ in range(50)]}


def dense_small(rng):
    # 50 numbers from 1 to 6, so repeats are everywhere and many groups match.
    return {"nums": [rng.int(1, 6) for _ in range(50)]}
