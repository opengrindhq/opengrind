"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_curve(rng):
    # Alternating flat and vertical edges with random steps, so the answer is spread over the whole curve.
    xs = [0]
    ys = [rng.int(0, 10_000)]
    while len(xs) < N:
        if len(xs) % 2 == 1:
            xs.append(xs[-1] + rng.int(1, 10))
            ys.append(ys[-1])
        else:
            y = rng.int(0, 10_000)
            while y == ys[-1]:
                y = rng.int(0, 10_000)
            xs.append(xs[-1])
            ys.append(y)
    return {"xs": xs, "ys": ys}


def full_height(rng):
    # One long flat edge at the height limit: the largest possible answer, 999990 x 10000.
    return {"xs": [10 * i for i in range(N)], "ys": [10_000] * N}
