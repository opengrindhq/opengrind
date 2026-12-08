"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_shop(rng):
    return {"customers": "".join("YN"[rng.int(0, 1)] for _ in range(N))}


def all_busy(rng):
    return {"customers": "Y" * N}


def all_quiet(rng):
    return {"customers": "N" * N}


def alternating_shop(rng):
    return {"customers": "YN" * (N // 2)}
