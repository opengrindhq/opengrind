"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_row(rng):
    return {"nums": [rng.int(1, 300) for _ in range(N)]}


def zigzag_row(rng):
    # The values swing between the two limits, so every gap is 299 and the whole row is valid.
    return {"nums": [1 if i % 2 == 0 else 300 for i in range(N)]}


def climb_row(rng):
    # The values climb steadily from 1 to 300, so consecutive gaps are only 0 or 1.
    return {"nums": [1 + i * 300 // N for i in range(N)]}
