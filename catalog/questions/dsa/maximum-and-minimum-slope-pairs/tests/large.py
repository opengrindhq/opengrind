"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 1000
LIMIT = 10 ** 9


def random_points(rng):
    points = []
    prev_x = None
    for _ in range(N):
        x = rng.int(-LIMIT, LIMIT)
        if x == prev_x:
            x = x - 1 if x > -LIMIT else x + 1
        points.append([x, rng.int(-LIMIT, LIMIT)])
        prev_x = x
    return {"points": points}


def extreme_points(rng):
    # The x values flip between the two limits, so every run is 2 * 10^9 wide and the products are as large as they get.
    return {"points": [[LIMIT if i % 2 == 0 else -LIMIT, rng.int(-LIMIT, LIMIT)] for i in range(N)]}


def collinear_points(rng):
    # Every point lies on the line y = x, so every slope is 1.
    return {"points": [[-LIMIT + 2000000 * i, -LIMIT + 2000000 * i] for i in range(N)]}
