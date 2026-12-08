"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1500


def random_binary(rng):
    # Only two letters, so long repeats exist and the non-overlap rule matters.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def periodic_text(rng):
    # A random block of 37 letters repeated, so many copies sit at fixed gaps.
    letters = "abcdefghijklmnopqrstuvwxyz"
    base = "".join(letters[rng.int(0, 25)] for _ in range(37))
    return {"s": (base * 41)[:N]}


def one_letter_run(rng):
    # One letter repeated: the answer is half the string.
    return {"s": "z" * N}
