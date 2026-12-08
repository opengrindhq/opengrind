# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    return {'resistance': [rng.int(0, 1_000_000_000) for _ in range(N)]}


def rising_row(rng):
    # Strictly rising resistance with wide steps: every building counts all earlier ones.
    return {'resistance': [i * 10_000 for i in range(N)]}


def few_values_row(rng):
    # Only 41 distinct levels, so most buildings repeat an earlier value.
    return {'resistance': [rng.int(0, 40) for _ in range(N)]}
