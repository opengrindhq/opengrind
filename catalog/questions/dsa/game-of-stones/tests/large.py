"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_batch(rng):
    return {"stones": [rng.int(1, 1_000_000_000) for _ in range(100_000)]}


def max_stones(rng):
    # Alternating the two largest sizes: no shortcut skips them, and every answer is First.
    return {"stones": [1_000_000_000 - (i % 2) for i in range(100_000)]}


def mixed_large(rng):
    return {"stones": [rng.int(1, 30) for _ in range(100_000)]}
