"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def many_cars(rng):
    # Short cars scattered along the line, so many of them overlap and some points stay uncovered.
    cars = []
    for _ in range(100):
        start = rng.int(1, 100)
        cars.append([start, rng.int(start, min(100, start + 5))])
    return {"nums": cars}


def wide_cars(rng):
    # One car covers the whole line, so the answer is 100; the rest sit inside it.
    cars = [[1, 100]]
    for _ in range(99):
        cars.append([rng.int(1, 50), rng.int(51, 100)])
    return {"nums": cars}
