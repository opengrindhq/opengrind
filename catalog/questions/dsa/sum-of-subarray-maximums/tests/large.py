# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def all_top_row(rng):
    # Every element at the upper limit: the largest possible total.
    return {"nums": [10_000] * N}


def all_bottom_row(rng):
    # Every element at the lower limit: the most negative total.
    return {"nums": [-10_000] * N}


def rising_row(rng):
    # Values climb from -10,000 up to 9,999 in steady steps.
    return {"nums": [i * 20_000 // N - 10_000 for i in range(N)]}
