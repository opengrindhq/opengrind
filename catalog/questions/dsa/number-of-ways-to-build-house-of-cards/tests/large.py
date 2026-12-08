"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_deck(rng):
    return {"n": rng.int(300, 450)}


def near_max_deck(rng):
    return {"n": 497}


def max_deck(rng):
    return {"n": 500}
