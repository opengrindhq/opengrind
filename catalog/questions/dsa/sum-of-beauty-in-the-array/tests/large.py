"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def ramp_row(rng):
    # Every value is bigger than all before it, so each middle index scores 2 and the scan must look at every earlier value.
    return {"nums": list(range(1, N + 1))}


def shuffled_row(rng):
    # Distinct values in a random order: a mix of scores.
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {"nums": vals}
