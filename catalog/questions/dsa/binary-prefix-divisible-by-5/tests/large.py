"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def thirty_three_bits(rng):
    # A leading 1, then 29 zeros, then 1, 0, 0. The number is 2^32 + 4, divisible by 5.
    return {"nums": [1] + [0] * 29 + [1, 0, 0]}


def max_random(rng):
    return {"nums": [rng.int(0, 1) for _ in range(100000)]}


def max_random_short(rng):
    return {"nums": [rng.int(0, 1) for _ in range(99999)]}


def max_all_ones(rng):
    return {"nums": [1] * 100000}


def max_all_zeros(rng):
    return {"nums": [0] * 100000}


def max_powers_of_two(rng):
    # One leading 1 and then zeros: every prefix is a power of two, never divisible by 5.
    return {"nums": [1] + [0] * 99999}
