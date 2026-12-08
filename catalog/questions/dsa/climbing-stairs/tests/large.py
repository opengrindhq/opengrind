"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_steps(rng):
    # The top of the allowed range: the largest answer the function must return.
    return {"n": 45}


def random_steps(rng):
    # A staircase between 30 and 45 steps, where plain recursion is already far too slow.
    return {"n": rng.int(30, 45)}
