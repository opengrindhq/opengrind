"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_mix(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(N)]}


def few_values(rng):
    # Only three values in play, so there are many ties and long runs of copies.
    picks = [-7, 0, 42]
    return {"nums": [picks[rng.int(0, 2)] for _ in range(N)]}


def distinct_values(rng):
    # 100 different values in random order: every count is 1, so only the tie rule decides.
    values = list(range(-100, 101))
    return {"nums": rng.sample(values, N)}
