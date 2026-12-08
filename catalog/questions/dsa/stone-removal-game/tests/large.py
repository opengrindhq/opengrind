"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def limit_max(rng):
    # The largest pile allowed.
    return {"n": 50}


def near_limit_48(rng):
    # Just below the largest pile: the game ends on a later turn than most small piles.
    return {"n": 48}


def near_limit_46(rng):
    return {"n": 46}
