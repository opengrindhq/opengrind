"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_bits(rng):
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(N))}


def sorted_block(rng):
    ones = rng.int(3000, 7000)
    return {"s": "1" * ones + "0" * (N - ones)}


def all_zeros(rng):
    return {"s": "0" * N}
