"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def full_ring(rng):
    # The extra street joins the two far ends, so every house sits on the ring.
    return {"n": N, "x": 1, "y": N}


def random_ends(rng):
    return {"n": N, "x": rng.int(1, N), "y": rng.int(1, N)}


def offset_ends(rng):
    # A short hang off one end and a short hang off the other end.
    return {"n": N, "x": rng.int(1, 1000), "y": rng.int(99000, N)}
