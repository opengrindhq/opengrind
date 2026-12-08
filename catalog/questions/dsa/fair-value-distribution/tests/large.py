N = 100_000


def balanced_bands(rng):
    # Ten scores with exactly 10,000 players each; ten rewards with exactly 10,000 copies each.
    points = [i % 10 for i in range(N)]
    rng.shuffle(points)
    values = [100 * j for j in range(10) for _ in range(10_000)]
    rng.shuffle(values)
    return {"points": points, "values": values}


def random_pool(rng):
    points = [rng.int(0, 1_000_000_000) for _ in range(N)]
    values = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"points": points, "values": values}


def all_max(rng):
    return {"points": [1_000_000_000] * N, "values": [1_000_000_000] * N}


def mirror_pool(rng):
    # The pool is a shuffled copy of the points, so every score has exactly enough copies of itself.
    points = [rng.int(0, 1_000_000_000) for _ in range(N)]
    values = list(points)
    rng.shuffle(values)
    return {"points": points, "values": values}
