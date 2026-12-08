"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def deep_balanced(rng):
    # Thirty-three thousand opening brackets, each with its own pair of closing brackets after it.
    return {"s": "(" * 33_333 + ")" * 66_666}


def skewed(rng):
    # About nine in ten brackets are opening, so most of them are left waiting at the end.
    return {"s": "".join("(" if rng.int(1, 10) <= 9 else ")" for _ in range(N))}


def random_brackets(rng):
    return {"s": "".join("(" if rng.int(0, 1) else ")" for _ in range(N))}
