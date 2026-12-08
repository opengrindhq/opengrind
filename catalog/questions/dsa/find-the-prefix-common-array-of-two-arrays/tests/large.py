"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_pair(rng):
    a = list(range(1, N + 1))
    b = list(range(1, N + 1))
    rng.shuffle(a)
    rng.shuffle(b)
    return {"a": a, "b": b}


def mirror_pair(rng):
    a = list(range(1, N + 1))
    rng.shuffle(a)
    return {"a": a, "b": list(reversed(a))}
