"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_full(rng):
    s = list(LETTERS)
    rng.shuffle(s)
    t = list(s)
    rng.shuffle(t)
    return {"s": "".join(s), "t": "".join(t)}


def random_partial(rng):
    s = rng.sample(list(LETTERS), 20)
    t = list(s)
    rng.shuffle(t)
    return {"s": "".join(s), "t": "".join(t)}
