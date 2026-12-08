"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_row(rng):
    arr = []
    for _ in range(1000):
        length = rng.int(0, 1000)
        arr.append("".join("ab"[rng.int(0, 1)] for _ in range(length)))
    target = "".join("ab"[rng.int(0, 1)] for _ in range(3))
    return {"arr": arr, "target": target}


def rising_row(rng):
    # Each string is one letter longer than the last, so the longest has the most matches.
    return {"arr": ["a" * (i + 1) for i in range(1000)], "target": "aa"}


def full_row(rng):
    # Every string and the target are at the limit; all counts tie, so the first string wins.
    return {"arr": ["a" * 1000 for _ in range(1000)], "target": "a" * 100}
