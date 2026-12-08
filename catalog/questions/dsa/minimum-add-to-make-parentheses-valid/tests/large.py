"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_brackets(rng):
    return {"s": "".join("(" if rng.int(0, 1) == 0 else ")" for _ in range(N))}


def mostly_open(rng):
    return {"s": "".join(")" if rng.int(0, 9) < 3 else "(" for _ in range(N))}


def closes_then_opens(rng):
    # Every closing bracket comes first, so none of them can be matched.
    return {"s": ")" * (N // 2) + "(" * (N // 2)}
