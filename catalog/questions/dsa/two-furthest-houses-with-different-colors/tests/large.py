"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_houses(rng):
    return {"colors": [rng.int(0, 100) for _ in range(N)]}


def alternating_ends(rng):
    # Colour 0 and colour 100 alternate, so the first and last houses differ.
    return {"colors": [0 if i % 2 == 0 else 100 for i in range(N)]}


def single_odd_middle(rng):
    # Every house is colour 50 except house 40, so the ends match and the best pair reaches house 40.
    colors = [50] * N
    colors[40] = 60
    return {"colors": colors}
