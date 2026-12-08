"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_boxes(rng):
    return {"cuboids": [[rng.int(1, 100), rng.int(1, 100), rng.int(1, 100)] for _ in range(N)]}


def same_boxes(rng):
    # Every box is the largest possible, so any box can stand on any other.
    return {"cuboids": [[100, 100, 100] for _ in range(N)]}


def staircase_boxes(rng):
    # Cubes of every size from 1 to 100, in a random order: the whole set stacks, sizes shrinking upward.
    boxes = [[i, i, i] for i in range(1, N + 1)]
    rng.shuffle(boxes)
    return {"cuboids": boxes}
