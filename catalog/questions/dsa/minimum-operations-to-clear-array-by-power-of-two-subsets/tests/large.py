"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 12


def random_row(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def powers_row(rng):
    # Small powers of two with random signs: many single and pair groups are valid.
    nums = []
    for _ in range(N):
        value = 2 ** rng.int(0, 5)
        nums.append(value if rng.int(0, 1) == 0 else -value)
    return {"nums": nums}


def capped_row(rng):
    # Every element at the negative limit: each square is 10^6 and no group of them is a power of 2.
    return {"nums": [-1000] * N}


def zeros_row(rng):
    return {"nums": [0] * N}
