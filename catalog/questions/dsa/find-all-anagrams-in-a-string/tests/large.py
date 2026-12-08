"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_letters(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    p = "".join("ab"[rng.int(0, 1)] for _ in range(7))
    return {"s": s, "p": p}


def repeat_run(rng):
    # One letter throughout: every stretch of the pattern is an anagram of it.
    return {"s": "a" * N, "p": "a" * (N // 2)}


def missing_letter(rng):
    # The text is random over a to y; the pattern needs a z, which the text never has.
    s = "".join(chr(97 + rng.int(0, 24)) for _ in range(N))
    p = "z" + "".join(chr(97 + rng.int(0, 24)) for _ in range(N // 2 - 1))
    return {"s": s, "p": p}
