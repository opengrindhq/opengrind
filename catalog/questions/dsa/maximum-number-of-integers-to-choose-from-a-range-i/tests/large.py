"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_banned(rng):
    return {"banned": [rng.int(1, N) for _ in range(N)], "n": N, "max_sum": rng.int(1, 50_000_000)}


def random_banned_huge_sum(rng):
    return {"banned": [rng.int(1, N) for _ in range(N)], "n": N, "max_sum": 1_000_000_000}


def all_but_last(rng):
    # Every number from 1 to 9999 is banned, so only 10000 is left.
    return {"banned": list(range(1, N)), "n": N, "max_sum": 1_000_000_000}


def sum_limit(rng):
    # One banned value, and a total that stops the walk part way up.
    return {"banned": [N], "n": N, "max_sum": 20_000_000}
