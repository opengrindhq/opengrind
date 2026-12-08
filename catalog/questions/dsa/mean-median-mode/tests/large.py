# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    return {'nums': [rng.int(0, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Values never drop, so no shortcut skips the scan.
    return {'nums': [i * 10_000 // N for i in range(N)]}


def full_row(rng):
    # Every value at the limit: the largest possible sum.
    return {'nums': [10_000] * N}


def small_range_row(rng):
    # Only four distinct values, so every value repeats many times.
    return {'nums': [rng.int(0, 3) for _ in range(N)]}
