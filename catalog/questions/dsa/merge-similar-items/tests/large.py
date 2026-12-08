"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def big_random(rng):
    # Values are drawn from 1 to 1000 without repeats inside a list, so some values are in both lists.
    values = list(range(1, 1001))
    rng.shuffle(values)
    items1 = [[v, rng.int(1, 1000)] for v in values[:600]]
    items2 = [[v, rng.int(1, 1000)] for v in values[300:]]
    return {"items1": items1, "items2": items2}


def big_disjoint(rng):
    # Each list takes half of the values, so no value is in both.
    values = list(range(1, 1001))
    rng.shuffle(values)
    items1 = [[v, rng.int(1, 1000)] for v in values[:500]]
    items2 = [[v, rng.int(1, 1000)] for v in values[500:]]
    return {"items1": items1, "items2": items2}


def big_all_shared(rng):
    # Both lists hold every value from 1 to 1000, in different orders, so every value is merged.
    values = list(range(1, 1001))
    rng.shuffle(values)
    items1 = [[v, rng.int(1, 1000)] for v in values]
    rng.shuffle(values)
    items2 = [[v, rng.int(1, 1000)] for v in values]
    return {"items1": items1, "items2": items2}
