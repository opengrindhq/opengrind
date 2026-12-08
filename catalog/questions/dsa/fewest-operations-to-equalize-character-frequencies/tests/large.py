"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def y_and_z(rng):
    # Only the last two letters: z cannot be changed, so the counts can only move through y.
    return {"s": "".join("yz"[rng.int(0, 1)] for _ in range(N))}


def one_dominant(rng):
    # Mostly a, with a few b, c and d scattered in.
    return {"s": "".join("a" if rng.int(1, 10) <= 8 else chr(97 + rng.int(1, 3)) for _ in range(N))}
