"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_limits(rng):
    return {"n": rng.int(-10**9, 10**9), "m": rng.int(1, 10**9)}


def random_big_m(rng):
    # Large divisors, so the two candidate multiples are far apart.
    return {"n": rng.int(-10**9, 10**9), "m": rng.int(10**8, 10**9)}


def negative_random(rng):
    # Negative first numbers, where rounding direction matters most.
    return {"n": rng.int(-10**9, -10**8), "m": rng.int(1, 10**6)}
