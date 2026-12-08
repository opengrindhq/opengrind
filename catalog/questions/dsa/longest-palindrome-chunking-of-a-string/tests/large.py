"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 1000


def random_ab(rng):
    return {"text": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def one_letter(rng):
    return {"text": "c" * N}


def mirrored(rng):
    # A random half followed by its reverse: many ends match, but not always in the first step.
    half = "".join("abc"[rng.int(0, 2)] for _ in range(N // 2))
    return {"text": half + half[::-1]}
