"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _letters(rng, n):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(n))


def random_spread(rng):
    # Random letters with a gap of 20: plenty of room, so an arrangement exists.
    return {"s": _letters(rng, 300000), "k": 20}


def heavy_letter(rng):
    # Half the string is one letter: a gap of 2 cannot hold it.
    return {"s": "a" * 150000 + _letters(rng, 150000), "k": 2}


def tight_26(rng):
    # 12 letters appear 11,539 times and 14 appear 11,538 times: a gap of 26 fits exactly.
    letters = []
    for i in range(26):
        letters += [LETTERS[i]] * (11539 if i < 12 else 11538)
    rng.shuffle(letters)
    return {"s": "".join(letters), "k": 26}


def no_room(rng):
    # Random letters with the gap equal to the length: any repeated letter is too close.
    return {"s": _letters(rng, 300000), "k": 300000}
