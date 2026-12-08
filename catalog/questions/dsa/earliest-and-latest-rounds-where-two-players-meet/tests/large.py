"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def far_pair(rng):
    # One chosen player from the front half of a 28-player row, the other from the back half.
    return {"n": 28, "first_player": rng.int(1, 14), "second_player": rng.int(15, 28)}


def near_pair(rng):
    # Two chosen players a few places apart, anywhere in the row.
    first = rng.int(1, 25)
    return {"n": 28, "first_player": first, "second_player": first + rng.int(1, 3)}
