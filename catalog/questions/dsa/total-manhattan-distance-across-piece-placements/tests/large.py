"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_square(rng):
    # 316 by 316 is the largest square grid with at most 10^5 cells.
    return {"m": 316, "n": 316, "k": rng.int(2, 316 * 316)}
