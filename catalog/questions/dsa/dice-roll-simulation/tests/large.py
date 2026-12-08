"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def random_caps(rng):
    n = rng.int(1, 300)
    return {"n": n, "roll_max": [rng.int(1, 15) for _ in range(6)]}


def big_random(rng):
    # Random limits at the roll-count limit.
    return {"n": N, "roll_max": [rng.int(1, 15) for _ in range(6)]}


def big_fifteen(rng):
    # Every limit at its maximum, so the runs barely matter.
    return {"n": N, "roll_max": [15, 15, 15, 15, 15, 15]}


def big_one(rng):
    # Every limit at its minimum, so no face may repeat at all.
    return {"n": N, "roll_max": [1, 1, 1, 1, 1, 1]}
