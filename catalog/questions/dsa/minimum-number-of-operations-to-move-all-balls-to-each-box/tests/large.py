"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_boxes(rng):
    return {"boxes": "".join("01"[rng.int(0, 1)] for _ in range(N))}


def all_balls(rng):
    return {"boxes": "1" * N}


def middle_ball(rng):
    # The ball's spot is itself random, so the test does not depend on a fixed middle.
    spot = rng.int(N // 3, 2 * N // 3)
    return {"boxes": "".join("1" if i == spot else "0" for i in range(N))}
