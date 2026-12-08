"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def swap_pair(rng):
    # Two positions of a 100-letter string swapped: the answer is yes.
    s1 = [chr(97 + rng.int(0, 25)) for _ in range(100)]
    i, j = rng.sample(range(100), 2)
    s2 = list(s1)
    s2[i], s2[j] = s2[j], s2[i]
    return {"s1": "".join(s1), "s2": "".join(s2)}


def one_change(rng):
    # One letter of a 100-letter string changed to the next letter: a single difference, so the answer is no.
    s1 = [chr(97 + rng.int(0, 25)) for _ in range(100)]
    i = rng.int(0, 99)
    s2 = list(s1)
    s2[i] = chr(97 + (ord(s1[i]) - 97 + 1) % 26)
    return {"s1": "".join(s1), "s2": "".join(s2)}


def random_pair(rng):
    # Two unrelated 100-letter strings: almost every position differs.
    s1 = [chr(97 + rng.int(0, 25)) for _ in range(100)]
    s2 = [chr(97 + rng.int(0, 25)) for _ in range(100)]
    return {"s1": "".join(s1), "s2": "".join(s2)}
