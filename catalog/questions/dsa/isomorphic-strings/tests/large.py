"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
ALPHABET = [chr(c) for c in range(33, 127)]  # printable ASCII, no space


def _renamed_pair(rng):
    # A random text over forty letters, and a consistent renaming of it to forty other letters.
    pool = rng.sample(ALPHABET, 40)
    renamed = rng.sample(ALPHABET, 40)
    rename = dict(zip(pool, renamed))
    s = [pool[rng.int(0, 39)] for _ in range(N)]
    t = [rename[c] for c in s]
    return s, t, rename


def random_pair(rng):
    s, t, _ = _renamed_pair(rng)
    return {"s": "".join(s), "t": "".join(t)}


def random_pair_broken(rng):
    # The same pair, with the first letter changed to the partner of a different letter: two letters now share one partner.
    s, t, rename = _renamed_pair(rng)
    first = s[0]
    other = next(c for c in s if c != first)
    t[0] = rename[other]
    return {"s": "".join(s), "t": "".join(t)}


def two_letters_clash(rng):
    # Almost all one letter, with a single different letter at the end, both mapped to the same letter.
    s = ["a"] * (N - 1) + ["b"]
    t = ["x"] * N
    return {"s": "".join(s), "t": "".join(t)}
