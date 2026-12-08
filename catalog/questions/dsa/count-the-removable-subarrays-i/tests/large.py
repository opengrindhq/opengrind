"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_list(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)]}


def equal_limit(rng):
    # Every value at the upper limit: only a removal that leaves at most one value works.
    return {"nums": [50] * N}


def steps_up(rng):
    # Multiplying the index by 7 (coprime to 50) gives every value from 1 to 50 once, in a scrambled order.
    return {"nums": [(i * 7) % 50 + 1 for i in range(N)]}
