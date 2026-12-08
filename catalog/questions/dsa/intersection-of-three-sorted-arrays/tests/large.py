"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

M = 1000
TOP = 2000


def random_overlap(rng):
    # Three random sorted lists of the full length; about a eighth of the values are shared.
    return {
        "arr1": sorted(rng.sample(list(range(1, TOP + 1)), M)),
        "arr2": sorted(rng.sample(list(range(1, TOP + 1)), M)),
        "arr3": sorted(rng.sample(list(range(1, TOP + 1)), M)),
    }


def odds_and_evens(rng):
    # The first two lists never share a value, so the answer is empty after a full scan.
    return {
        "arr1": list(range(1, TOP, 2)),
        "arr2": list(range(2, TOP + 1, 2)),
        "arr3": list(range(1, M + 1)),
    }


def full_overlap(rng):
    # Three identical full-length lists: every value is an answer.
    same = list(range(1001, TOP + 1))
    return {"arr1": same, "arr2": list(same), "arr3": list(same)}
