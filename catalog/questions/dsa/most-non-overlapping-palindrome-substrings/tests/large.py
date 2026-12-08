"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_binary(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "k": rng.int(1, 6)}


def whole_palindrome(rng):
    half = "".join(chr(97 + rng.int(0, 25)) for _ in range(N // 2))
    return {"s": half + half[::-1], "k": N}


def all_a(rng):
    return {"s": "a" * N, "k": 1}
