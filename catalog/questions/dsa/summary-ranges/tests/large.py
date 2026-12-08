"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_block(rng):
    # Twenty distinct small numbers, sorted: a mix of runs and gaps.
    return {"nums": sorted(set(rng.int(-100, 100) for _ in range(20)))[:20]}


def long_run(rng):
    # Twenty numbers in a row, starting anywhere in the 32-bit range.
    start = rng.int(-2147483648, 2147483628)
    return {"nums": [start + i for i in range(20)]}


def wide_random(rng):
    # Twenty distinct numbers spread across the whole 32-bit range.
    return {"nums": sorted(set(rng.int(-2147483648, 2147483647) for _ in range(20)))[:20]}
