"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_500(rng):
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(500))}


def random_max(rng):
    # Random digits at the full length.
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(10000))}


def alternating_max(rng):
    # Alternating from the first character, with one character flipped in the middle.
    chars = ["0" if i % 2 == 0 else "1" for i in range(10000)]
    chars[5000] = "1" if chars[5000] == "0" else "0"
    return {"s": "".join(chars)}


def zeros_max(rng):
    return {"s": "0" * 10000}
