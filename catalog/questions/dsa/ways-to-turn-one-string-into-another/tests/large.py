"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500_000


def random_binary_rotation(rng):
    # Two letters at random, and t is s moved around by a random amount.
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    shift = rng.int(1, N - 1)
    return {"s": s, "t": s[shift:] + s[:shift], "k": rng.int(10 ** 14, 10 ** 15)}


def skewed_rotation(rng):
    # One odd letter in a sea of the same letter: almost every move looks the same.
    s = "b" + "a" * (N - 1)
    return {"s": s, "t": s[7:] + s[:7], "k": 10 ** 15}


def periodic_doubling(rng):
    # A string that repeats every two letters, so many shifts give the same string.
    s = "ab" * (N // 2)
    return {"s": s, "t": s, "k": 10 ** 9}
