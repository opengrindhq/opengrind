"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def alternating(rng):
    # Neighbours always differ, so every gap needs a fix and the total runs past 2^31.
    return {"s": "01" * 50000}


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(100000))}


def one_flip(rng):
    # One 1 at the start, then zeros: the cheapest fix is flipping that first character alone.
    return {"s": "1" + "0" * 99999}
