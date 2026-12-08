"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def sorted_rotation(rng):
    values = list(range(1, 101))
    k = rng.int(1, 99)
    return {"nums": values[k:] + values[:k]}


def shuffled(rng):
    values = list(range(1, 101))
    rng.shuffle(values)
    return {"nums": values}


def near_sorted(rng):
    values = list(range(1, 101))
    k = rng.int(1, 99)
    row = values[k:] + values[:k]
    i, j = rng.sample(range(100), 2)
    row[i], row[j] = row[j], row[i]
    return {"nums": row}
