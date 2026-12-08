# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"flowers": [rng.int(0, 10_000) for _ in range(N)]}


def gapped_row(rng):
    # Every type is a multiple of 5, so a purchase frees only its own type.
    return {"flowers": [rng.int(0, 2_000) * 5 for _ in range(N)]}


def full_row(rng):
    # Every flower at the top type: one purchase frees them all.
    return {"flowers": [10_000] * N}
