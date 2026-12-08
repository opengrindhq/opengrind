"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_large(rng):
    # A large library with the goal at its limit: most playlists are long, and every replay rule applies.
    n = rng.int(60, 99)
    return {"n": n, "goal": 100, "k": rng.int(0, n - 1)}


def few_large(rng):
    # A small library played for the full 100 plays: the replay rule decides almost everything.
    n = rng.int(2, 10)
    return {"n": n, "goal": 100, "k": rng.int(0, n - 1)}
