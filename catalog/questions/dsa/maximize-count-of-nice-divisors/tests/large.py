"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_random(rng):
    return {"prime_factors": rng.int(100_000_000, 1_000_000_000)}


def big_leftover(rng):
    # Leaves one factor over after the groups of three, the case that needs the pair of twos.
    return {"prime_factors": 3 * rng.int(100_000_000, 333_333_333) + 1}
