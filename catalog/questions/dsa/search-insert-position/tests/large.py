"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_sorted(rng):
    values = sorted(rng.sample(list(range(-10000, 10001)), 10000))
    return {"nums": values, "target": rng.int(-10000, 10000)}


def all_below(rng):
    # Every value is below the target, so the answer is the very end of the list.
    return {"nums": list(range(-10000, 0)), "target": 10000}


def even_steps(rng):
    # Every second value from -10,000 up to 9,998, with a random target in range.
    return {"nums": [2 * i for i in range(-5000, 5000)], "target": rng.int(-10000, 10000)}
