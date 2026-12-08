"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_a(rng):
    return {"s": "a" * N}


def random_ab(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def periodic_block(rng):
    # A short random block repeated: every position starts a long match, so the scores stay large.
    block = "".join("abc"[rng.int(0, 2)] for _ in range(37))
    return {"s": (block * (N // 37 + 1))[:N]}
