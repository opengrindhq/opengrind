"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_text(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "part": "ab"}


def cascade(rng):
    return {"s": "a" * 500 + "b" * 500, "part": "ab"}


def whole_text(rng):
    s = "".join("abc"[rng.int(0, 2)] for _ in range(N))
    return {"s": s, "part": s}
