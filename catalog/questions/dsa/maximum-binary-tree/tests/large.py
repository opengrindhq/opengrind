"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def rising_full(rng):
    # Every value bigger than the one before: the tree leans left all the way down.
    return {"nums": list(range(N))}


def falling_full(rng):
    # Every value smaller than the one before: the tree leans right all the way down.
    return {"nums": list(range(N, 0, -1))}


def random_full(rng):
    # 1000 distinct values picked from 0 to 1000, in random order.
    return {"nums": rng.sample(list(range(1001)), N)}
