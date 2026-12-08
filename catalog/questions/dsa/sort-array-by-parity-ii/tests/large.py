"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
HALF = N // 2


def random_mix(rng):
    # Half even, half odd, shuffled.
    values = [2 * rng.int(0, 500) for _ in range(HALF)] + [2 * rng.int(0, 499) + 1 for _ in range(HALF)]
    rng.shuffle(values)
    return {"nums": values}


def evens_then_odds(rng):
    # Every even value first, then every odd value: all of them out of place.
    evens = [2 * rng.int(0, 500) for _ in range(HALF)]
    odds = [2 * rng.int(0, 499) + 1 for _ in range(HALF)]
    return {"nums": evens + odds}


def zeros_then_ones(rng):
    # Only two distinct values: the smallest even and the smallest odd.
    return {"nums": [0] * HALF + [1] * HALF}
