"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_full(rng):
    return {"grades": [rng.int(1, 100000) for _ in range(N)]}


def all_top_grades(rng):
    # Every grade at the limit: the answer depends only on the head count.
    return {"grades": [100000] * N}


def exact_triangle_size(rng):
    # 446 groups use 446 * 447 / 2 = 99,681 students exactly, so the count sits right on a boundary.
    return {"grades": [rng.int(1, 100000) for _ in range(99681)]}
