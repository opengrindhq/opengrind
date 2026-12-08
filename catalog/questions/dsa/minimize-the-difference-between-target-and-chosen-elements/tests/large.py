"""Generators for the large tests: 70 by 70 grids at the limits, drawn from the harness's seeded rng."""


def random_grid(rng):
    # Every value from 1 to 70, and a target anywhere up to 800.
    return {"mat": [[rng.int(1, 70) for _ in range(70)] for _ in range(70)], "target": rng.int(1, 800)}


def all_top(rng):
    # Every value at the top of its range. Every total is 4900, so a target of 800 leaves a gap of 4100.
    return {"mat": [[70] * 70 for _ in range(70)], "target": 800}


def all_ones(rng):
    # Every value at the bottom of its range. Every total is 70, so a target of 1 leaves a gap of 69.
    return {"mat": [[1] * 70 for _ in range(70)], "target": 1}
