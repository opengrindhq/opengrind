"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_big(rng):
    return {"n": rng.int(500_000_000, 1_000_000_000)}


def big_prime(rng):
    # 999,999,937 is the largest prime below 10^9.
    return {"n": 999_999_937}


def power_of_two(rng):
    # 2 to the 29th power: many repeated factors, and a leftover of 1 at the end.
    return {"n": 536_870_912}
