N = 100000


def random_points(rng):
    seen = set()
    points = []
    while len(points) < N:
        x = rng.int(-100000000, 100000000)
        y = rng.int(-100000000, 100000000)
        if (x, y) not in seen:
            seen.add((x, y))
            points.append([x, y])
    return {"points": points}


def few_rows(rng):
    ys = [rng.int(-100000000, 100000000) for _ in range(300)]
    seen = set()
    points = []
    while len(points) < N:
        x = rng.int(-100000000, 100000000)
        y = ys[rng.int(0, 299)]
        if (x, y) not in seen:
            seen.add((x, y))
            points.append([x, y])
    return {"points": points}


def two_rows(rng):
    # Two full rows of 50,000 points each: the count is about 1.56 times 10 to the 18th.
    return {"points": [[i, 0] for i in range(50000)] + [[i, 1] for i in range(50000)]}
