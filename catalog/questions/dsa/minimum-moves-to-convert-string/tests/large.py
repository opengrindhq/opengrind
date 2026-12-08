"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_string(rng):
    return {"s": "".join("X" if rng.int(0, 1) else "O" for _ in range(N))}


def all_x(rng):
    return {"s": "X" * N}


def sparse_x(rng):
    # One X every fourth cell, so no move can cover two of them.
    return {"s": "XOOO" * (N // 4)}
