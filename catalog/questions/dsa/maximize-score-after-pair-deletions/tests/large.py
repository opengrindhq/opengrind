# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def random_row(rng):
    return {"nums": [rng.int(-10000, 10000) for _ in range(N)]}


def rising_row(rng):
    # Values climb from -5000 to 4999, so no shortcut skips the scan.
    return {"nums": [i * 10000 // N - 5000 for i in range(N)]}


def full_row(rng):
    # Every value at the limit: the largest possible total.
    return {"nums": [10000] * N}


def alternating_row(rng):
    # Odd length, swinging between the two limits.
    return {"nums": [-10000 if i % 2 == 0 else 10000 for i in range(99999)]}
