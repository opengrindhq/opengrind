"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def many_singles(rng):
    # 100,000 lists of one value each: the most lists allowed, with the fewest values per list.
    return {"arrays": [[rng.int(-10000, 10000)] for _ in range(100000)]}


def long_lists(rng):
    # 200 lists of 500 sorted values: the longest lists allowed, using the full budget of values.
    return {"arrays": [sorted(rng.int(-10000, 10000) for _ in range(500)) for _ in range(200)]}


def many_pairs(rng):
    # 50,000 lists of two sorted values each.
    return {"arrays": [sorted([rng.int(-10000, 10000), rng.int(-10000, 10000)]) for _ in range(50000)]}
