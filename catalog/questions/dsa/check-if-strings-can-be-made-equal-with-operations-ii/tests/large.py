"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _random_string(rng, alphabet):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(N))


def _reshuffled(rng, s):
    # Shuffle the letters at even positions and at odd positions separately: the result is reachable.
    even = list(s[0::2])
    odd = list(s[1::2])
    rng.shuffle(even)
    rng.shuffle(odd)
    out = [""] * len(s)
    out[0::2] = even
    out[1::2] = odd
    return "".join(out)


def shuffled_groups(rng):
    s1 = _random_string(rng, LETTERS)
    return {"s1": s1, "s2": _reshuffled(rng, s1)}


def one_letter_off(rng):
    s1 = _random_string(rng, LETTERS)
    s2 = list(_reshuffled(rng, s1))
    # Swap one even-position letter for a different letter: the even group no longer matches.
    i = 2 * rng.int(0, (N - 1) // 2)
    s2[i] = "a" if s2[i] != "a" else "b"
    return {"s1": s1, "s2": "".join(s2)}


def two_letters(rng):
    s1 = _random_string(rng, "az")
    return {"s1": s1, "s2": _reshuffled(rng, s1)}
