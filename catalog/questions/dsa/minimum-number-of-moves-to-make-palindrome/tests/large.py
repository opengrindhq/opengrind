"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs(rng):
    # Every letter appears in pairs, so the string can always become a palindrome; the pairs are shuffled.
    letters = [chr(97 + rng.int(0, 25)) for _ in range(1000)]
    chars = letters + letters
    rng.shuffle(chars)
    return {"s": "".join(chars)}


def random_odd(rng):
    # Pairs plus one extra letter, which becomes the odd letter in the middle of the palindrome.
    letters = [chr(97 + rng.int(0, 25)) for _ in range(999)]
    chars = letters + letters + [chr(97 + rng.int(0, 25))]
    rng.shuffle(chars)
    return {"s": "".join(chars)}


def same_letters(rng):
    # One letter repeated to the length limit.
    return {"s": chr(97 + rng.int(0, 25)) * 2000}
