"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def half_and_half(rng):
    # Every b first, then every a: the best cut sits in the middle.
    return {"s": "b" * (N // 2) + "a" * (N // 2)}


def random_ab(rng):
    return {"s": "".join("a" if rng.int(0, 1) else "b" for _ in range(N))}


def alternating_long(rng):
    return {"s": "ab" * (N // 2)}
