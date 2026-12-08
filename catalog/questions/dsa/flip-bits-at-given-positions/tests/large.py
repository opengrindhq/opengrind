"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_flips(rng):
    return {"num": rng.int(1, 1_000_000_000), "positions": [rng.int(1, 31) for _ in range(N)]}


def repeated_top_bit(rng):
    # An even number of flips on the top bit: the answer is the number itself.
    return {"num": 1_000_000_000, "positions": [31] * N}


def cycling_positions(rng):
    # Every position from 1 to 31 again and again, so the flips are spread across the whole range.
    return {"num": 987654321, "positions": [i % 31 + 1 for i in range(N)]}
