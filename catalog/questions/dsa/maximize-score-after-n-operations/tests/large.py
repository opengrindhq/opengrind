"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

TOP = 1_000_000
SIZE = 14  # the most numbers the statement allows


def random_values(rng):
    # Fourteen numbers across the whole range, so few pairs share a large factor.
    return {"nums": [rng.int(1, TOP) for _ in range(SIZE)]}


def shared_factor(rng):
    # Every number is a multiple of one base, so most pairs share a large gcd.
    base = rng.int(1, 20_000)
    return {"nums": [base * rng.int(1, 50) for _ in range(SIZE)]}
