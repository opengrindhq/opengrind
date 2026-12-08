"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_strings(rng):
    out = []
    for _ in range(N):
        length = rng.int(1, 100)
        out.append("".join(LETTERS[rng.int(0, 25)] for _ in range(length)))
    return {"strings": out}


def same_last_letter(rng):
    out = []
    for _ in range(N):
        body = "".join(LETTERS[rng.int(0, 25)] for _ in range(99))
        out.append(body + "q")
    return {"strings": out}


def few_distinct(rng):
    pool = ["".join(LETTERS[rng.int(0, 25)] for _ in range(100)) for _ in range(3)]
    return {"strings": [pool[rng.int(0, 2)] for _ in range(N)]}
