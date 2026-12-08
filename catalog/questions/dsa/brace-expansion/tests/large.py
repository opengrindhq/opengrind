"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_groups(rng):
    # Plain letters and groups of two or three distinct letters, up to just under the 50-character limit.
    s = ""
    while len(s) < 40:
        if rng.int(0, 2) == 0:
            s = s + chr(rng.int(97, 122))
        else:
            count = rng.int(2, 3)
            letters = []
            while len(letters) < count:
                c = chr(rng.int(97, 106))
                if c not in letters:
                    letters.append(c)
            s = s + "{" + ",".join(letters) + "}"
    return {"s": s}


def small_groups(rng):
    # A short string with a few groups, small enough to check by hand.
    s = ""
    for _ in range(4):
        s = s + chr(rng.int(97, 122))
        letters = []
        while len(letters) < 2:
            c = chr(rng.int(97, 106))
            if c not in letters:
                letters.append(c)
        s = s + "{" + ",".join(letters) + "}"
    return {"s": s}


def pairs_and_tail(rng):
    # Eight groups of two letters, then ten plain letters: 40 + 10 characters.
    s = ""
    for _ in range(8):
        s = s + "{a,b}"
    tail = ""
    for _ in range(10):
        tail = tail + chr(rng.int(120, 122))
    return {"s": s + tail}


def long_letters(rng):
    # Fifty random letters, with no braces at all.
    s = ""
    for _ in range(50):
        s = s + chr(rng.int(97, 122))
    return {"s": s}
