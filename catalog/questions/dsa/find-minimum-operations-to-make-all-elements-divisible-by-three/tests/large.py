"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_all_ones(rng):
    return {"nums": [1] * 50}


def max_all_fifties(rng):
    return {"nums": [50] * 50}


def max_random(rng):
    return {"nums": [rng.int(1, 50) for _ in range(50)]}


def max_multiples(rng):
    # Every value is a multiple of 3 between 3 and 48, so no moves are needed.
    return {"nums": [3 * rng.int(1, 16) for _ in range(50)]}


def small_random(rng):
    count = rng.int(1, 8)
    return {"nums": [rng.int(1, 10) for _ in range(count)]}
