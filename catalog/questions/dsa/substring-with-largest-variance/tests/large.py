"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def small_random(rng):
    # Thirty letters from a four-letter alphabet, so repeats are common.
    return {"s": "".join("abcd"[rng.int(0, 3)] for _ in range(30))}


def random_text(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def two_blocks(rng):
    # A long run of a's, then a long run of b's: the best substring takes most of the a's and one b.
    return {"s": "a" * 5_000 + "b" * 5_000}


def alternating(rng):
    return {"s": "ab" * 5_000}


def z_then_a(rng):
    # Both ends of the alphabet at the length limit.
    return {"s": "z" * (N - 1) + "a"}
