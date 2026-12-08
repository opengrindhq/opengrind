"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_short(rng):
    n = rng.int(10, 12)
    return {"boxes": [rng.int(1, 4) for _ in range(n)]}


def random_mid(rng):
    n = rng.int(20, 24)
    return {"boxes": [rng.int(1, 5) for _ in range(n)]}


def random_max(rng):
    # Colours across the whole range, so most runs are short and the right merges are the hard part.
    return {"boxes": [rng.int(1, 100) for _ in range(N)]}


def two_colours_max(rng):
    # Two colours at the limit length: many merge options, the hardest shape for a search.
    return {"boxes": [rng.int(1, 2) for _ in range(N)]}


def alternating_max(rng):
    return {"boxes": [100 if i % 2 == 0 else 99 for i in range(N)]}


def all_same_max(rng):
    return {"boxes": [100] * N}
