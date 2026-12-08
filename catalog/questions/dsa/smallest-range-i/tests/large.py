"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_list(rng):
    # Random values across the whole allowed range, with k also chosen at random.
    return {"nums": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(0, 10_000)}


def all_equal_long(rng):
    # Every value the same, at the top of the range, with k at its limit.
    return {"nums": [10_000] * N, "k": 10_000}


def sorted_long(rng):
    # Values climb from 0 to 9,999 in order, so the ends are the extremes; k is large but not enough to close the gap.
    return {"nums": list(range(N)), "k": 4_000}
