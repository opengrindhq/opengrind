"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def random_binary(rng):
    text = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    pattern = "".join("ab"[rng.int(0, 1)] for _ in range(3))
    return {"text": text, "pattern": pattern}


def all_a(rng):
    return {"text": "a" * N, "pattern": "a" * 25000}


def long_miss(rng):
    return {"text": "a" * N, "pattern": "a" * 24999 + "b"}
