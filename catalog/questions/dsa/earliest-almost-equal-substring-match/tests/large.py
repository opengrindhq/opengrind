"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def one_flip(rng):
    # A pattern copied from a random spot in s, with one letter changed, so an answer exists near that spot.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    length = 40_000
    start = rng.int(0, N - length - 1)
    pattern = list(s[start:start + length])
    at = rng.int(0, length - 1)
    pattern[at] = "a" if pattern[at] != "a" else "b"
    return {"s": s, "pattern": "".join(pattern)}


def no_window(rng):
    # s is all a's. The pattern differs from a in its last two letters, so every window differs in two.
    return {"s": "a" * N, "pattern": "a" * (50_000 - 2) + "bc"}


def small_alphabet(rng):
    s = "".join("abc"[rng.int(0, 2)] for _ in range(N))
    length = rng.int(3, 12)
    pattern = "".join("abc"[rng.int(0, 2)] for _ in range(length))
    return {"s": s, "pattern": pattern}
