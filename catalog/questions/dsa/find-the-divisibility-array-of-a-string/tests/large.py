"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _digits(rng):
    return "".join(str(rng.int(0, 9)) for _ in range(N))


def random_digits(rng):
    # Random digits with a random modulus anywhere up to 10^9.
    return {"word": _digits(rng), "m": rng.int(1, 1_000_000_000)}


def small_modulus(rng):
    # Random digits with a small modulus, so many prefixes are multiples.
    return {"word": _digits(rng), "m": rng.int(2, 9)}


def zeros_big_modulus(rng):
    # Every prefix is zero, so every entry is a multiple. The modulus is at its largest.
    return {"word": "0" * N, "m": 1_000_000_000}
