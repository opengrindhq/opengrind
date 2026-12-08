# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 500


def random_cloud(rng):
    seen = set()
    pts = []
    while len(pts) < N:
        x = rng.int(-1000, 1000)
        y = rng.int(-1000, 1000)
        if (x, y) not in seen:
            seen.add((x, y))
            pts.append([x, y])
    return {"points": pts}


def grid_cloud(rng):
    grid = [[x, y] for x in range(-11, 12) for y in range(-11, 11)]
    return {"points": rng.sample(grid, N)}


def two_rails(rng):
    xs = list(range(-1000, 1001))
    bottom = rng.sample(xs, 250)
    top = rng.sample(xs, 250)
    return {"points": [[x, -1000] for x in bottom] + [[x, 1000] for x in top]}
