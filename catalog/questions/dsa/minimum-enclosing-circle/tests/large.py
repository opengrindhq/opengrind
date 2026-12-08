N = 100000


def random_cloud(rng):
    return {"xs": [rng.int(-10000, 10000) for _ in range(N)], "ys": [rng.int(-10000, 10000) for _ in range(N)]}


def corner_cloud(rng):
    # Only the four corners of the square, so most points repeat.
    return {"xs": [rng.int(0, 1) * 20000 - 10000 for _ in range(N)], "ys": [rng.int(0, 1) * 20000 - 10000 for _ in range(N)]}


def line_cloud(rng):
    # Points on the x-axis, rising from one end to the other.
    return {"xs": [i * 20000 // N - 10000 for i in range(N)], "ys": [0 for _ in range(N)]}
