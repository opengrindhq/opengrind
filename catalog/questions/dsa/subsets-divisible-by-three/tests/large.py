"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def all_max_row(rng):
    # Every value at the limit: every triple works, so the answer is as large as it gets.
    return {"nums": [1_000_000_000] * N}


def mixed_row(rng):
    # Remainders mostly 1 and 2, with few zeros, so the three counts are very uneven.
    out = []
    for _ in range(N):
        r = 0 if rng.int(0, 9) == 0 else rng.int(1, 2)
        out.append(rng.int(0, 333_333_332) * 3 + r)
    return {"nums": out}
