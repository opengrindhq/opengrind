"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 1000


def random_row(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def odd_row(rng):
    # Every value is odd, so two odd squares sum to a number that is 2 mod 4, never a square.
    return {"nums": [2 * rng.int(0, 4_999) + 1 for _ in range(N)]}


def planted_row(rng):
    vals = [rng.int(1, 10_000) for _ in range(N - 3)]
    vals += [3_000, 4_000, 5_000]
    rng.shuffle(vals)
    return {"nums": vals}


def full_max(rng):
    return {"nums": [10_000] * N}
