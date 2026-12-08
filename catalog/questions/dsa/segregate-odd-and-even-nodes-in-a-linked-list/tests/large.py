"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Random values across the whole allowed range, negatives included.
    return {"head": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def counting_up(rng):
    # The values 0 to 99,999 in order: the odd ones must all move ahead of the even ones.
    return {"head": list(range(N))}


def same_value(rng):
    # Every node holds the same odd value, so nothing moves and the whole list comes back as it was.
    return {"head": [7] * N}
