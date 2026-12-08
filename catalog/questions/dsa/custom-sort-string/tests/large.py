"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _text(rng, n, letters):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(n))


def _shuffled(rng):
    letters = list(LETTERS)
    rng.shuffle(letters)
    return letters


def large_random(rng):
    letters = _shuffled(rng)
    order = "".join(letters[: rng.int(10, 20)])
    return {"order": order, "s": _text(rng, 200, LETTERS)}


def large_missing(rng):
    # Only z is in order, and z never appears in s.
    return {"order": "z", "s": _text(rng, 200, LETTERS[:25])}


def large_partial(rng):
    letters = _shuffled(rng)
    return {"order": "".join(letters[:13]), "s": _text(rng, 200, LETTERS)}
