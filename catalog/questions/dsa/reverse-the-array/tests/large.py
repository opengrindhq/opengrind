"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def ascending_values(rng):
    # Every value distinct and rising, so the answer is the same list falling.
    return {"nums": [i * 20_000 - 1_000_000_000 for i in range(N)]}


def alternating_limits(rng):
    # Both limits, taking turns, with an even count: the list has no middle value.
    return {"nums": [1_000_000_000 if i % 2 else -1_000_000_000 for i in range(N)]}
