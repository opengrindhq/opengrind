# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def digit_row(rng):
    # Single digits only, so two numbers share a digit only when they are equal.
    return {"nums": [rng.int(1, 9) for _ in range(N)]}


def nines_row(rng):
    # Every number is near the top of the range and contains a 9, so all of them can chain.
    return {"nums": [999_999_999 - i for i in range(N)]}
