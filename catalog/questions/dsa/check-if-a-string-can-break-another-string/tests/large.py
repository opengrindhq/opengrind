"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    s1 = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    s2 = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"s1": s1, "s2": s2}


def dominant_shift(rng):
    # Every letter of s2 is one step later than the letter at the same place in s1.
    s1 = "".join(chr(97 + rng.int(0, 24)) for _ in range(N))
    s2 = "".join(chr(ord(c) + 1) for c in s1)
    return {"s1": s1, "s2": s2}


def all_z_against_a(rng):
    return {"s1": "z" * N, "s2": "a" * N}
