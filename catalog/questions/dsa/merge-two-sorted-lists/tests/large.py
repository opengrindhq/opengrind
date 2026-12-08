"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random(rng):
    # 50 sorted values in each list, drawn from the full value range.
    first = sorted(rng.int(-100, 100) for _ in range(50))
    second = sorted(rng.int(-100, 100) for _ in range(50))
    return {"list1": first, "list2": second}


def max_extremes(rng):
    # Every node in list1 holds the smallest value and every node in list2 holds the largest.
    return {"list1": [-100] * 50, "list2": [100] * 50}
