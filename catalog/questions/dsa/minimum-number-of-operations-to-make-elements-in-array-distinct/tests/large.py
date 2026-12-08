"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def distinct_shuffled(rng):
    # A hundred different values in random order: no step is needed, and the scan must still read them all.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"nums": values}


def random_hundred(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}


def same_hundred(rng):
    value = rng.int(1, 100)
    return {"nums": [value] * N}
