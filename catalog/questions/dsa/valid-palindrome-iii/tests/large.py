"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_text(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"s": s, "k": rng.int(900, 1000)}


def binary_text(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "k": rng.int(300, 600)}


def full_budget(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"s": s, "k": N}


def tight_budget(rng):
    # Far fewer removals than a random string needs, so a search that tries both ends never finishes.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"s": s, "k": rng.int(300, 400)}
