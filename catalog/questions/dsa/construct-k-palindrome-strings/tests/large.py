"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"
N = 100_000


def scattered_letters(rng):
    # Random letters: about half the letters end up with an odd count, far more than a small k allows.
    s = "".join(ALPHABET[rng.int(0, 25)] for _ in range(N))
    return {"s": s, "k": rng.int(1, 9)}


def doubled_letters(rng):
    # Every letter appears an even number of times, and k is the largest it can be.
    half = [ALPHABET[rng.int(0, 25)] for _ in range(N // 2)]
    s = half + half
    rng.shuffle(s)
    return {"s": "".join(s), "k": N}


def one_odd_letter(rng):
    # Paired letters plus one extra letter: exactly one letter has an odd count, so one palindrome fits.
    half = [ALPHABET[rng.int(0, 25)] for _ in range((N - 3) // 2)]
    s = half + half + [ALPHABET[rng.int(0, 25)]]
    rng.shuffle(s)
    return {"s": "".join(s), "k": 1}
