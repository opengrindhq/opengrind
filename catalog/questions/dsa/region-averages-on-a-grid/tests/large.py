"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 500


def random_picture(rng):
    # Every intensity random across the whole range, with the largest threshold: many patches are smooth.
    return {"image": [[rng.int(0, 255) for _ in range(SIZE)] for _ in range(SIZE)], "threshold": 255}


def smooth_picture(rng):
    # Intensities close to mid-grey, so most neighbours are within a moderate threshold.
    return {"image": [[min(255, max(0, 128 + rng.int(-20, 20))) for _ in range(SIZE)] for _ in range(SIZE)],
            "threshold": 40}


def banded_picture(rng):
    # Horizontal bands of equal intensity, with threshold zero: only patches inside one band are smooth.
    return {"image": [[(r // 3) * 7 % 256 for _ in range(SIZE)] for r in range(SIZE)], "threshold": 0}
