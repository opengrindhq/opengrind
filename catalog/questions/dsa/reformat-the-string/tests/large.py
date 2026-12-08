"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _mix(rng, letters, digits):
    chars = [chr(97 + rng.int(0, 25)) for _ in range(letters)] + [chr(48 + rng.int(0, 9)) for _ in range(digits)]
    rng.shuffle(chars)
    return "".join(chars)


def balanced_mix(rng):
    # The limit length, with equal piles: an arrangement exists and the first kind has to be chosen.
    return {"s": _mix(rng, 250, 250)}


def letters_heavy(rng):
    # The limit length with far more letters than digits: no arrangement exists.
    return {"s": _mix(rng, 300, 200)}


def digits_heavy(rng):
    # The limit length with far more digits than letters: no arrangement exists.
    return {"s": _mix(rng, 190, 310)}
