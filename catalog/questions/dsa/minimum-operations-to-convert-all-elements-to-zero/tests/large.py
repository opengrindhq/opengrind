"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(0, 100_000) for _ in range(N)]}


def zero_heavy_row(rng):
    # About one value in three is a zero, so the row is split into many short runs.
    out = []
    for _ in range(N):
        v = rng.int(0, 2)
        out.append(0 if v == 0 else rng.int(1, 100_000))
    return {"nums": out}


def dense_row(rng):
    # Values close to the limit, drawn from only 1001 possible values, so many repeat.
    return {"nums": [rng.int(99_000, 100_000) for _ in range(N)]}
