"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_single(rng):
    return {"strings": ["".join(LETTERS[rng.int(0, 25)] for _ in range(N))]}


def random_batch(rng):
    # Ten strings, each over its own random set of letters, so the distinct counts vary.
    strings = []
    for _ in range(10):
        size = rng.int(1, 26)
        pool = LETTERS[:size]
        strings.append("".join(pool[rng.int(0, size - 1)] for _ in range(10_000)))
    return {"strings": strings}


def same_letter(rng):
    return {"strings": ["q" * N]}
