"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def alternating(rng):
    # Starts with 1 and alternates, so the whole list balances.
    return {"nums": [1 - i % 2 for i in range(N)]}


def mostly_ones(rng):
    # Almost all ones, so the longest balanced stretch is short.
    return {"nums": [0 if rng.int(1, 200) == 1 else 1 for _ in range(N)]}
