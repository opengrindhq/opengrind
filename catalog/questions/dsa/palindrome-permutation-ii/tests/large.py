"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def pairs_shuffled(rng):
    letters = list("aabbccddeeffgghh")
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def random_pairs(rng):
    letters = []
    for _ in range(8):
        letter = "abcdefghijklmnopqrstuvwxyz"[rng.int(0, 25)]
        letters += [letter, letter]
    rng.shuffle(letters)
    return {"s": "".join(letters)}
