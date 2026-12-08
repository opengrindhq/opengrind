"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 40_000


def random_bits(rng):
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(N))}


def sparse_zeros(rng):
    # About one character in seven is a zero, so long stretches of ones get broken up.
    return {"s": "".join("0" if rng.int(1, 7) == 1 else "1" for _ in range(N))}


def all_ones(rng):
    # Every substring has no zeros, so every one of the 800,020,000 substrings counts.
    return {"s": "1" * N}
