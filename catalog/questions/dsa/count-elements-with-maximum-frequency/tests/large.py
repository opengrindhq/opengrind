"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}


def one_value_row(rng):
    return {"nums": [100] * N}


def every_value_row(rng):
    values = list(range(1, 101))
    rng.shuffle(values)
    return {"nums": values}
