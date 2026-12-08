"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_text(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def skewed_text(rng):
    # Mostly "a", with the other letters sprinkled in, so most substrings have a large top count.
    return {"s": "".join("a" if rng.int(0, 9) < 8 else chr(98 + rng.int(0, 24)) for _ in range(N))}


def periodic_text(rng):
    # A fixed six-letter pattern repeated to the limit: no randomness, just a long string.
    pattern = "bdfmpz"
    return {"s": (pattern * (N // len(pattern) + 1))[:N]}
