"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def shuffled_pair(rng):
    # A random text of 50,000 letters, and the same letters shuffled into a second text.
    letters = "abcdefghijklmnopqrstuvwxyz"
    s = [letters[rng.int(0, 25)] for _ in range(50000)]
    t = list(s)
    rng.shuffle(t)
    return {"s": "".join(s), "t": "".join(t)}


def one_letter_off(rng):
    # The same as shuffled_pair, but one letter in the second text is changed.
    letters = "abcdefghijklmnopqrstuvwxyz"
    s = [letters[rng.int(0, 25)] for _ in range(50000)]
    t = list(s)
    rng.shuffle(t)
    i = rng.int(0, 49999)
    t[i] = "a" if t[i] != "a" else "b"
    return {"s": "".join(s), "t": "".join(t)}


def all_z_but_one(rng):
    # 50,000 z's against 49,999 z's and one y.
    return {"s": "z" * 50000, "t": "z" * 49999 + "y"}
