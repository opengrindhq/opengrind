"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    # Full 32-bit range, so the extreme values turn up now and then.
    return {"nums": [rng.int(-2_147_483_648, 2_147_483_647) for _ in range(N)]}


def few_values(rng):
    # Only eleven distinct values, so repeats dominate and the top three are easy to lose.
    return {"nums": [rng.int(-5, 5) for _ in range(N)]}
