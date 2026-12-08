"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def distinct_row(rng):
    # Every value differs, so no position has a copy anywhere else.
    vals = [i * 7 - 350000 for i in range(N)]
    rng.shuffle(vals)
    return {"nums": vals}


def two_values(rng):
    # Only two values, so almost every position has copies on both sides.
    return {"nums": [rng.int(1, 2) for _ in range(N)]}
