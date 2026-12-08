"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    return {"arr": [rng.int(1, 10_000) for _ in range(N)]}


def falling_run(rng):
    # Strictly falling from the top value, so the only place to change is at the far right.
    return {"arr": [10_000 - i for i in range(N)]}


def few_values(rng):
    # Only three distinct values, so the choice among equal copies decides the answer again and again.
    return {"arr": [rng.int(1, 3) for _ in range(N)]}


def rising_then_dip(rng):
    # Sorted up to the limit, with the last two values swapped: a single drop, at the very end.
    arr = [i + 1 for i in range(N)]
    arr[-1], arr[-2] = arr[-2], arr[-1]
    return {"arr": arr}
