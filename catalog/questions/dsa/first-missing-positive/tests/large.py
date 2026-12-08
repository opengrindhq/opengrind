"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def shuffled_run(rng):
    # Every value from 2 to N + 1, in random order: only the 1 is missing.
    values = list(range(2, N + 2))
    rng.shuffle(values)
    return {"nums": values}


def ascending_run(rng):
    # 1 to N in order: every value up to N is present, so the answer is N + 1.
    return {"nums": list(range(1, N + 1))}


def noise(rng):
    # Full 32-bit range, with the limits in play.
    return {"nums": [rng.int(-2_147_483_648, 2_147_483_647) for _ in range(N)]}
