"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_fifteen(rng):
    # Forty leaves, every one at the largest allowed value.
    return {"arr": [15] * 40}


def sawtooth(rng):
    # Forty leaves that climb from 1 to 15 and start again, so the largest leaves come in runs.
    return {"arr": [i % 15 + 1 for i in range(40)]}


def random_forty(rng):
    # Forty leaves chosen at random from 1 to 15.
    return {"arr": [rng.int(1, 15) for _ in range(40)]}
