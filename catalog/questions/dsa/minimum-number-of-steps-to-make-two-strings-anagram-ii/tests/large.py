"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_letters(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    t = "".join(chr(97 + rng.int(0, 25)) for _ in range(150_000))
    return {"s": s, "t": t}


def a_against_z(rng):
    # The longest strings at the limit, with no letter in common.
    return {"s": "a" * N, "t": "z" * N}


def two_letters(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    t = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "t": t}
