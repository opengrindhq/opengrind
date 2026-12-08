"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10


def random_perm(rng):
    # The whole range 0 to N - 1 at the size limit, shuffled.
    values = list(range(N))
    rng.shuffle(values)
    return {"arr": values}
