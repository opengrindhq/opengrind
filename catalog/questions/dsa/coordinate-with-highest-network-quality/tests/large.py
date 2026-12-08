"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TOWERS = 50
MAX = 50


def random_towers(rng):
    # Fifty towers anywhere on the plane, each with any quality, and a radius that can cover the whole plane.
    towers = [[rng.int(0, MAX), rng.int(0, MAX), rng.int(0, MAX)] for _ in range(TOWERS)]
    return {"towers": towers, "radius": rng.int(1, MAX)}


def sparse_towers(rng):
    # Fifty towers with a short radius: most points are reached by none or by only a few towers.
    towers = [[rng.int(0, MAX), rng.int(0, MAX), rng.int(1, MAX)] for _ in range(TOWERS)]
    return {"towers": towers, "radius": rng.int(1, 4)}
