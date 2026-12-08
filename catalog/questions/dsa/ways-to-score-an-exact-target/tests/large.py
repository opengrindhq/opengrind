"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_points(rng):
    # 50 kinds of 50 questions, each worth 50 points, with the target at its largest.
    return {"target": 1000, "types": [[50, 50] for _ in range(50)]}


def random_kinds(rng):
    # 50 kinds with counts and point values anywhere from 1 to 50.
    return {"target": 1000, "types": [[rng.int(1, 50), rng.int(1, 50)] for _ in range(50)]}


def small_points(rng):
    # 50 kinds with point values from 1 to 5, so many combinations reach the target.
    return {"target": 1000, "types": [[rng.int(1, 50), rng.int(1, 5)] for _ in range(50)]}
