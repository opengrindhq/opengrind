"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_board(rng):
    # The largest allowed n.
    return {"n": 100}


def near_max_board(rng):
    # One below the largest allowed n.
    return {"n": 99}
