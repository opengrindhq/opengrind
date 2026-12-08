"""Generators for the large tests, at the constraint limit of 50 characters. Each takes the harness's seeded `rng` and
returns the arguments by name. The expected answers are computed by the build, never written here."""

N = 50
ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.!"


def _pick(rng):
    return ALPHABET[rng.int(0, len(ALPHABET) - 1)]


def random_password(rng):
    return {"password": "".join(_pick(rng) for _ in range(N))}


def stretch_password(rng):
    # Stretches of equal characters, 3 to 9 long, with ordinary characters between them.
    chars = []
    while len(chars) < N:
        ch = _pick(rng)
        chars += [ch] * rng.int(3, 9)
        chars.append(_pick(rng))
    return {"password": "".join(chars[:N])}


def mixed_remainders(rng):
    # Long stretches of 4 to 8 equal characters, so the stretch lengths fall on every remainder.
    chars = []
    while len(chars) < N:
        ch = _pick(rng)
        chars += [ch] * rng.int(4, 8)
    return {"password": "".join(chars[:N])}
