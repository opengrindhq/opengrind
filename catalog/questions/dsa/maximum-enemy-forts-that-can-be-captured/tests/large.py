"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_row(rng):
    # Every spot is an own fort, an empty spot or an enemy fort, chosen at random.
    return {"forts": [rng.int(-1, 1) for _ in range(1000)]}


def single_gap(rng):
    # One fort of ours at the start, a long run of enemy forts, and an empty spot at the end.
    return {"forts": [1] + [0] * 998 + [-1]}
