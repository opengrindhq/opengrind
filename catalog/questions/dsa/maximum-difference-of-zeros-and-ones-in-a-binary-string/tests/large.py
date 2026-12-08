"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def random_bits(rng):
    return {"s": "".join('01'[rng.int(0, 1)] for _ in range(N))}


def mostly_ones(rng):
    return {"s": "".join('1' if rng.int(0, 9) < 8 else '0' for _ in range(N))}


def all_zeros(rng):
    return {"s": "0" * N}
