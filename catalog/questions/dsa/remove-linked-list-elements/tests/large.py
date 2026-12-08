"""Generators for the large tests, at the constraint limit of 10,000 nodes. Each takes the harness's seeded `rng`
and returns the arguments by name. The expected answers are computed by the build, never written here."""

N = 10_000


def _values(rng, count, lo, hi):
    return [rng.int(lo, hi) for _ in range(count)]


def no_match(rng):
    # Values from 1 to 49, and the value to remove is 50, the largest allowed: nothing is removed.
    return {"head": _values(rng, N, 1, 49), "val": 50}


def deep_list(rng):
    # Random values from 1 to 50, removing one of them, so matches are scattered through the list.
    return {"head": _values(rng, N, 1, 50), "val": rng.int(1, 50)}


def all_match_long(rng):
    # Every node holds the value to remove.
    return {"head": [50] * N, "val": 50}
