"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_long(rng):
    # Random lowercase letters: a few pairs form, and the points come from the random values.
    return {
        "s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)),
        "x": rng.int(1, 10_000),
        "y": rng.int(1, 10_000),
    }


def random_ab_only(rng):
    # Only a and b, at random: plenty of pairs form, and removals keep exposing new ones.
    return {
        "s": "".join("ab"[rng.int(0, 1)] for _ in range(N)),
        "x": rng.int(1, 10_000),
        "y": rng.int(1, 10_000),
    }


def ab_repeat(rng):
    # "ab" repeated: every pair can go, and the largest value of x is used.
    return {"s": "ab" * 50_000, "x": 10_000, "y": 1}


def mid_random(rng):
    # Five hundred letters from a, b, x and y.
    return {
        "s": "".join("abxy"[rng.int(0, 3)] for _ in range(500)),
        "x": rng.int(1, 10_000),
        "y": rng.int(1, 10_000),
    }
