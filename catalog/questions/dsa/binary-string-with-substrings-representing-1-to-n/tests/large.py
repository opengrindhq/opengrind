"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def ones_run(rng):
    # A full-length run of ones with the largest n.
    return {"s": "1" * N, "n": 10**9}


def random_bits_huge(rng):
    # A random string of full length with the largest n: far more numbers than the string can spell.
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(N)), "n": 10**9}


def random_bits_small(rng):
    # A random string of full length with a small n, which such a string usually spells.
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(N)), "n": rng.int(1, 40)}


def concatenated_numbers(rng):
    # The spellings of 1 to 150 written one after another. The string is 953 characters long.
    return {"s": "".join(bin(i)[2:] for i in range(1, 151)), "n": 150}
