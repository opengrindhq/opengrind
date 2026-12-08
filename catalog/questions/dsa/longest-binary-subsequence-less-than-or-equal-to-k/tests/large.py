"""Generators for the small random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LONG = 1000


def _bits(rng, count):
    return "".join("01"[rng.int(0, 1)] for _ in range(count))


def small_bits(rng):
    return {"s": _bits(rng, rng.int(1, 12)), "k": rng.int(1, 50)}


def random_bits(rng):
    return {"s": _bits(rng, LONG), "k": rng.int(1, 10**9)}


def all_ones(rng):
    return {"s": "1" * LONG, "k": 10**9}


def mostly_zeros(rng):
    chars = ["0"] * LONG
    for _ in range(3):
        chars[rng.int(0, LONG - 1)] = "1"
    return {"s": "".join(chars), "k": rng.int(1, 1000)}
