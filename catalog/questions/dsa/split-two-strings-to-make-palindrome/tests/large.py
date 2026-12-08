"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000
HALF = 50_000


def random_letters(rng):
    return {
        "a": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)),
        "b": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)),
    }


def middle_meet(rng):
    # The left half of a and the right half of b are mirror images, so one join is a palindrome.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(HALF))
    t = "".join(chr(97 + rng.int(0, 25)) for _ in range(HALF))
    u = "".join(chr(97 + rng.int(0, 25)) for _ in range(HALF))
    return {"a": s + t, "b": u + s[::-1]}


def all_a(rng):
    return {"a": "a" * N, "b": "a" * N}
