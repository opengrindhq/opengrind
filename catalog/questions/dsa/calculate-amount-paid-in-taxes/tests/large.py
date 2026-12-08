"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_brackets(rng):
    uppers = sorted(rng.sample(range(1, 1000), 99)) + [1000]
    brackets = [[u, rng.int(0, 100)] for u in uppers]
    return {"brackets": brackets, "income": rng.int(0, 1000)}


def full_brackets(rng):
    # 100 brackets, every one at 100 percent: the income of 1000 is taxed in full.
    return {"brackets": [[10 * i, 100] for i in range(1, 101)], "income": 1000}


def rising_brackets(rng):
    # The rate climbs by one percent per bracket, and the income is random so it can end anywhere.
    return {"brackets": [[10 * i, i] for i in range(1, 101)], "income": rng.int(0, 1000)}
