"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1_000_000


def random_mixed(rng):
    # Equal brackets in a random order: the answer depends on how the closers fall.
    chars = ["["] * (N // 2) + ["]"] * (N // 2)
    rng.shuffle(chars)
    return {"s": "".join(chars)}


def skewed_run(rng):
    # Every closing bracket comes before every opening one.
    return {"s": "]" * (N // 2) + "[" * (N // 2)}


def deep_run(rng):
    # Already balanced, nested as deep as the string allows.
    return {"s": "[" * (N // 2) + "]" * (N // 2)}
