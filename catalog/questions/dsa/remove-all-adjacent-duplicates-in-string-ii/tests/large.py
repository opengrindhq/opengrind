"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def block_runs(rng):
    # Nine runs of 10,000 a's, each followed by a b, then 9,991 c's that are too short to go.
    return {"s": ("a" * 10_000 + "b") * 9 + "c" * 9_991, "k": 10_000}


def random_binary(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(100_000)), "k": 2}


def random_three(rng):
    return {"s": "".join("abc"[rng.int(0, 2)] for _ in range(100_000)), "k": 5}
