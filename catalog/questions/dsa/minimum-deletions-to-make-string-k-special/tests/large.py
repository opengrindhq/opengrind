"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_word(rng):
    # Letters drawn at random from all 26, with a random k in the lower range.
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)), "k": rng.int(0, 50)}


def skewed_word(rng):
    # One letter fills almost the whole string; ten other letters appear once each.
    return {"word": "a" * 99_990 + "bcdefghijk", "k": 0}


def max_k_word(rng):
    # One letter only, with k at its limit: nothing needs deleting.
    return {"word": "q" * N, "k": 100_000}
