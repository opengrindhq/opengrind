"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_list(rng):
    # A thousand numbers spread across the whole allowed range.
    return {"nums": [rng.int(1, 100_000) for _ in range(1000)]}


def all_top(rng):
    # Every number at the upper limit: six digits each, 6,000 digits in all.
    return {"nums": [100_000] * 1000}


def powers_of_ten(rng):
    # Numbers that are a single one followed by zeros, so most of the digits are zeros.
    return {"nums": [10 ** rng.int(0, 5) for _ in range(1000)]}
