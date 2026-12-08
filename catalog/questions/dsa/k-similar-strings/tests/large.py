"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdef"


def random_pair(rng):
    a = [LETTERS[rng.int(0, 5)] for _ in range(20)]
    b = a[:]
    rng.shuffle(b)
    return {"s1": "".join(a), "s2": "".join(b)}


def sorted_target(rng):
    a = [LETTERS[rng.int(0, 5)] for _ in range(20)]
    return {"s1": "".join(a), "s2": "".join(sorted(a))}


def two_letters(rng):
    # Only a and f: many repeats, so the search sees the same strings again and again.
    a = ["a" if rng.int(0, 1) == 0 else "f" for _ in range(20)]
    return {"s1": "".join(a), "s2": "".join(sorted(a))}
