"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_large(rng):
    return {"head": [rng.int(-100000, 100000) for _ in range(50000)]}


def ascending_large(rng):
    # Values rise steadily from -100,000 to just under 100,000. Each node walks past every node already placed.
    return {"head": [-100000 + i * 4 for i in range(50000)]}


def extremes_large(rng):
    # The two limits alternate, so every value is either the largest or the smallest allowed.
    return {"head": [100000, -100000] * 25000}
