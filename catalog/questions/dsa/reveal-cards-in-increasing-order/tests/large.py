"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_deck(rng):
    return {"deck": rng.sample(range(1, 10**6 + 1), N)}


def falling_deck(rng):
    return {"deck": [10**6 - i for i in range(N)]}


def rising_deck(rng):
    return {"deck": [i + 1 for i in range(N)]}


def odd_count_deck(rng):
    return {"deck": rng.sample(range(1, 10**6 + 1), N - 1)}
