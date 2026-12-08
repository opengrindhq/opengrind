"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

ALPHA = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"s": "".join(ALPHA[rng.int(0, 25)] for _ in range(100000)), "k": rng.int(1, 26)}


def one_letter_run(rng):
    return {"s": "a" * 100000, "k": 1}


def alphabet_cycle(rng):
    # The alphabet over and over: any run of 26 letters has every letter, so at most 25 is the answer.
    return {"s": (ALPHA * 3847)[:100000], "k": 25}
