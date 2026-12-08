"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_rotation(rng):
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(100))
    k = rng.int(0, 99)
    return {"s": s, "goal": s[k:] + s[:k]}


def random_near(rng):
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(100))
    k = rng.int(0, 99)
    goal = s[k:] + s[:k]
    other = "a" if goal[-1] != "a" else "b"
    return {"s": s, "goal": goal[:-1] + other}
