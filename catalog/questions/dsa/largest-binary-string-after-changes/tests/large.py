"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"binary": "".join("1" if rng.int(0, 1) else "0" for _ in range(N))}


def all_zeros(rng):
    return {"binary": "0" * N}


def ones_then_zeros(rng):
    return {"binary": "1" * (N // 2) + "0" * (N // 2)}
