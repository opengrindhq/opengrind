"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_jumbled(rng):
    mapping = list(range(10))
    rng.shuffle(mapping)
    return {"mapping": mapping, "nums": [rng.int(0, 999_999_999) for _ in range(N)]}


def repeated_jumbled(rng):
    # Only a few hundred different numbers, so many share a new value and the tie rule decides a lot.
    mapping = list(range(10))
    rng.shuffle(mapping)
    return {"mapping": mapping, "nums": [rng.int(0, 99) * 10_000_000 + rng.int(0, 3) for _ in range(N)]}


def all_max(rng):
    mapping = list(range(10))
    rng.shuffle(mapping)
    return {"mapping": mapping, "nums": [999_999_999] * N}
