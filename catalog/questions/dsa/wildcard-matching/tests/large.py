"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 2000


def _text(rng):
    return "".join(chr(97 + rng.int(0, 2)) for _ in range(LENGTH))


def slow_star(rng):
    # Twenty-five stars, each in front of an a, then a b the text never has: every split is tried and fails.
    return {"s": "a" * LENGTH, "p": "*a" * 24 + "*b"}


def derived_true(rng):
    # Build a pattern from the text itself, so the answer is yes. Stars cover runs of the text.
    s = _text(rng)
    pieces = []
    i = 0
    while i < len(s):
        r = rng.int(0, 99)
        if r < 3:
            pieces.append("*")
            i += 1 + rng.int(0, 5)
        elif r < 15:
            pieces.append("?")
            i += 1
        else:
            pieces.append(s[i])
            i += 1
    return {"s": s, "p": "".join(pieces)}


def random_pattern(rng):
    chars = []
    for _ in range(rng.int(1500, LENGTH)):
        r = rng.int(0, 99)
        if r < 2:
            chars.append("*")
        elif r < 12:
            chars.append("?")
        else:
            chars.append(chr(97 + rng.int(0, 1)))
    return {"s": _text(rng), "p": "".join(chars)}
