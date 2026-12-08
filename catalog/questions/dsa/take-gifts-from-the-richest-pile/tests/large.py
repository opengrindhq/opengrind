"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_piles(rng):
    # A thousand piles of random size, and a thousand seconds: the largest piles shrink many times over.
    return {"gifts": [rng.int(1, 1_000_000_000) for _ in range(1000)], "k": 1000}


def all_max(rng):
    # Every pile at the limit, so every second takes a pile from the top of a long tie.
    return {"gifts": [1_000_000_000] * 1000, "k": 1000}


def one_big(rng):
    # One huge pile among small ones: the huge pile is picked again and again before the others matter.
    return {"gifts": [1_000_000_000] + [rng.int(1, 50) for _ in range(999)], "k": 1000}
