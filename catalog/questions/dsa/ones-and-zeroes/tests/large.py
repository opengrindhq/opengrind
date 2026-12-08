"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _binary(rng, lo, hi):
    # A string of 0s and 1s whose length is from lo to hi.
    length = rng.int(lo, hi)
    return "".join("1" if rng.int(0, 1) else "0" for _ in range(length))


def random_small(rng):
    count = rng.int(1, 8)
    strs = [_binary(rng, 1, 6) for _ in range(count)]
    return {"strs": strs, "m": rng.int(1, 6), "n": rng.int(1, 6)}


def random_large(rng):
    strs = [_binary(rng, 1, 100) for _ in range(600)]
    return {"strs": strs, "m": rng.int(1, 100), "n": rng.int(1, 100)}


def full_budget_large(rng):
    # Every string at the length limit, with both budgets at their limit.
    strs = [_binary(rng, 100, 100) for _ in range(600)]
    return {"strs": strs, "m": 100, "n": 100}


def all_zeros_large(rng):
    # Six hundred copies of the longest all-zero string: the zero budget is the only limit.
    return {"strs": ["0" * 100 for _ in range(600)], "m": 100, "n": 100}


def duplicates_large(rng):
    # Only three different strings, repeated across the list.
    pool = [_binary(rng, 1, 4) for _ in range(3)]
    strs = [pool[rng.int(0, 2)] for _ in range(600)]
    return {"strs": strs, "m": rng.int(50, 100), "n": rng.int(50, 100)}
