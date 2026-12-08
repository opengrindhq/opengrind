"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(0, 1) for _ in range(N)]}


def half_heads_row(rng):
    # Heads first, then tails: the best flip is the whole tails half.
    return {"arr": [1] * (N // 2) + [0] * (N - N // 2)}


def all_tails_row(rng):
    # Every coin is tails: flipping the whole row gives the largest answer.
    return {"arr": [0] * N}
