"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    return {"reward_values": [rng.int(1, 2000) for _ in range(2000)]}


def ramp_values(rng):
    # Every value from 1 to 2000, shuffled: both limits appear, and the order is never sorted.
    values = list(range(1, 2001))
    rng.shuffle(values)
    return {"reward_values": values}


def narrow_values(rng):
    # Many repeats of a few small values: the answer stays small, and duplicates matter.
    return {"reward_values": [rng.int(1, 5) for _ in range(2000)]}
