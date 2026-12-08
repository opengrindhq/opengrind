"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_twenty(rng):
    # Twenty rods of random length up to 250: the total stays under the limit of 5000.
    return {"rods": [rng.int(1, 250) for _ in range(20)]}


def equal_twenty(rng):
    # Twenty rods of 250 use the whole total limit: ten rods on each post.
    return {"rods": [250] * 20}


def mixed_twenty(rng):
    # Nineteen short rods and one long rod, with the total under the limit.
    rods = [rng.int(1, 200) for _ in range(19)]
    return {"rods": rods + [rng.int(1, 1000)]}
