"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_int(rng):
    return {"n": rng.int(1, 2147483647)}


def random_alternating(rng):
    # Long bit strings that start with 1 and alternate, from 20 to 30 bits, so they are never
    # one of the small examples. Half of them get one bit flipped, which breaks the pattern.
    length = rng.int(20, 30)
    bits = [(i + 1) % 2 for i in range(length)]
    if rng.int(0, 1) == 1:
        at = rng.int(1, length - 1)
        bits[at] = 1 - bits[at]
    value = 0
    for bit in bits:
        value = value * 2 + bit
    return {"n": value}
