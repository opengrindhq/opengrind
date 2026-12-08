"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_mix(rng):
    # About half the characters are question marks; the rest are random letters.
    chars = [chr(97 + rng.int(0, 25)) if rng.int(0, 1) else "?" for _ in range(N)]
    return {"s": "".join(chars)}


def all_marks(rng):
    # Nothing but question marks: every letter gets used.
    return {"s": "?" * N}


def skewed(rng):
    # Mostly the letter z, with question marks scattered in.
    chars = ["z" if rng.int(0, 9) else "?" for _ in range(N)]
    return {"s": "".join(chars)}
