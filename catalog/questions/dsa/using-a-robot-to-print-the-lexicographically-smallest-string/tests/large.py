"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))}


def z_then_a(rng):
    # Fifty thousand z's followed by fifty thousand a's: the whole block of a's must go out before any z.
    return {"s": "z" * 50000 + "a" * 50000}


def reversed_alphabet(rng):
    # The alphabet backwards, repeated, so every letter is followed by smaller ones most of the time.
    return {"s": ("zyxwvutsrqponmlkjihgfedcba" * 3847)[:100000]}
