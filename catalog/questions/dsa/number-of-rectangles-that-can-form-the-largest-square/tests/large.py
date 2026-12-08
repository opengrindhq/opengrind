"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rectangles(rng):
    # One thousand rectangles with both sides from 1 to 1000.
    rectangles = []
    while len(rectangles) < 1000:
        a = rng.int(1, 1000)
        b = rng.int(1, 1000)
        if a != b:
            rectangles.append([a, b])
    return {"rectangles": rectangles}


def all_billion(rng):
    # Every rectangle is 1000000000 by 999999999, in both orders, so every square has the same side.
    return {"rectangles": [[1000000000, 999999999] if i % 2 == 0 else [999999999, 1000000000] for i in range(1000)]}


def random_billion(rng):
    # One thousand random rectangles with sides up to 10^9.
    rectangles = []
    while len(rectangles) < 1000:
        a = rng.int(1, 1000000000)
        b = rng.int(1, 1000000000)
        if a != b:
            rectangles.append([a, b])
    return {"rectangles": rectangles}
