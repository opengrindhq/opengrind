"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_lines(rng):
    v = [rng.int(-10000, 10000) for _ in range(8)]
    return {"a": v[0:2], "b": v[2:4], "p": v[4:6], "q": v[6:8]}


def corner_lines(rng):
    # Line AB runs from the left edge to the right edge; line PQ runs from the top edge to the bottom edge.
    return {"a": [-10000, rng.int(-10000, 10000)], "b": [10000, rng.int(-10000, 10000)], "p": [rng.int(-10000, 10000), 10000], "q": [rng.int(-10000, 10000), -10000]}
