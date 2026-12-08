"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(0, 10**6) for _ in range(N)]}


def zero_every_fifth(rng):
    # A zero every fifth number closes a piece early and again and again.
    return {"nums": [0 if i % 5 == 0 else rng.int(1, 10**6) for i in range(N)]}


def same_top_value(rng):
    # Every number at the limit: they all share a bit, so one piece is the answer.
    return {"nums": [10**6] * N}
