"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cloud(rng):
    # Ten distinct points scattered over the whole 0 to 100 square.
    points = []
    while len(points) < 10:
        p = [rng.int(0, 100), rng.int(0, 100)]
        if p not in points:
            points.append(p)
    return {"points": points}


def two_columns(rng):
    # Two columns of five points each, at random heights: the best box sits between neighbouring heights.
    xs = rng.sample(list(range(0, 101)), 2)
    ys = rng.sample(list(range(0, 101)), 5)
    points = [[x, y] for x in xs for y in ys]
    rng.shuffle(points)
    return {"points": points}


def frame_points(rng):
    # The four corners of the square, plus three points on the bottom edge and three on the top edge.
    # The whole square is blocked by its own edge points, so only smaller boxes can count.
    points = [[0, 0], [100, 0], [0, 100], [100, 100]]
    for x in rng.sample(list(range(1, 100)), 3):
        points.append([x, 0])
    for x in rng.sample(list(range(1, 100)), 3):
        points.append([x, 100])
    rng.shuffle(points)
    return {"points": points}
