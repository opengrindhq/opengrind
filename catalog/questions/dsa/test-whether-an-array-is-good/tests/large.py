"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(100000)]}


def multiples_of_720(rng):
    # Every number shares the factor 720, so the array is not good; 720 times 1,388,888 stays within the limit.
    return {"nums": [720 * rng.int(1, 1388888) for _ in range(100000)]}


def near_limit(rng):
    return {"nums": [rng.int(10**9 - 10**5, 10**9) for _ in range(100000)]}
