"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_list(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def tied_list(rng):
    # Small values repeat often, so many numbers share a score and the tie rule decides the order.
    return {"nums": [rng.int(0, 99) for _ in range(N)]}


def rising_list(rng):
    return {"nums": [i * 10_000 for i in range(N)]}
