"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_bits(rng):
    bits = "".join(str(rng.int(0, 1)) for _ in range(N))
    return {"s": bits, "k": rng.int(1, 20)}


def spaced_ones(rng):
    # A one every 17 characters: every window of four ones has the same length and the same text.
    return {"s": "".join("1" if i % 17 == 0 else "0" for i in range(N)), "k": 4}


def all_ones_full_k(rng):
    # k equals the length of the string: the whole string is the only candidate.
    return {"s": "1" * N, "k": N}
