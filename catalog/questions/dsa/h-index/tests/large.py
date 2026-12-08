"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_row(rng):
    return {"citations": [rng.int(0, 1000) for _ in range(N)]}


def skewed_row(rng):
    # Half the papers sit at the top count and half have none: the answer is the top count.
    values = [1000] * (N // 2) + [0] * (N - N // 2)
    rng.shuffle(values)
    return {"citations": values}


def full_row(rng):
    # Every paper at the top count.
    return {"citations": [1000] * N}
