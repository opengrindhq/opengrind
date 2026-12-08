"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_ring(rng):
    return {"colors": [rng.int(0, 1) for _ in range(N)], "k": rng.int(3, N)}


def zigzag_ring(rng):
    # Perfect alternation around an even ring: every group qualifies, so the answer is the ring size.
    return {"colors": [i % 2 for i in range(N)], "k": N}


def seam_ring(rng):
    # An odd ring that alternates everywhere except at the seam, where the last tile matches the first.
    return {"colors": [i % 2 for i in range(N - 1)], "k": 50_000}


def runs_ring(rng):
    # Blocks of one colour, 1 to 40 tiles long, so the groups are cut short by many breaks.
    colors = []
    while len(colors) < N:
        colors += [rng.int(0, 1)] * rng.int(1, 40)
    return {"colors": colors[:N], "k": rng.int(3, 30)}
