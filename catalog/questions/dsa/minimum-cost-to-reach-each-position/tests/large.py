"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_fees(rng):
    # A hundred fees chosen at random from the allowed range.
    return {"cost": [rng.int(1, 100) for _ in range(N)]}


def rising_fees(rng):
    # Fees 1 to 100 in order: the cheapest person is always the first.
    return {"cost": [i + 1 for i in range(N)]}


def falling_fees(rng):
    # Fees 100 down to 1: each person behind is cheaper, so the answer is the fee itself.
    return {"cost": [100 - i for i in range(N)]}
