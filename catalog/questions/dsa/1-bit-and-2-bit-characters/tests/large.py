"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_bits(rng):
    # Random bits at the full length, ending with the required 0.
    return {"bits": [rng.int(0, 1) for _ in range(999)] + [0]}


def all_ones_long(rng):
    # Ones all the way to the final 0: every pair of bits is a two-bit character, so the final 0 is its second half.
    return {"bits": [1] * 999 + [0]}


def alternating_long(rng):
    # The pattern 1, 0 repeated: every pair of bits is a two-bit character.
    return {"bits": [1, 0] * 500}
