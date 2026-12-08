"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rotation(rng):
    values = sorted(rng.sample(range(-5000, 5001), 5000))
    split = rng.int(0, 4999)
    return {"nums": values[split:] + values[:split]}


def moved_once_more(rng):
    values = sorted(rng.sample(range(-5000, 5001), 5000))
    return {"nums": values[1:] + values[:1]}


def moved_halfway(rng):
    values = sorted(rng.sample(range(-5000, 5001), 5000))
    return {"nums": values[2500:] + values[:2500]}
