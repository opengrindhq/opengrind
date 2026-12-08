"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_colors(rng):
    # Fifty colors, each used at least once, with random weights and a mid-sized knapsack.
    m = 50
    colors = list(range(1, m + 1)) + [rng.int(1, m) for _ in range(N - m)]
    rng.shuffle(colors)
    weights = [rng.int(1, 100) for _ in range(N)]
    return {"m": m, "capacity": rng.int(2000, 5000), "weights": weights, "colors": colors}


def dense_colors(rng):
    # Twenty colors with five stones each, and many stones sharing the same weight.
    m = 20
    colors = [i % m + 1 for i in range(N)]
    weights = [rng.int(50, 100) for _ in range(N)]
    return {"m": m, "capacity": rng.int(1000, 3000), "weights": weights, "colors": colors}


def heavy_colors(rng):
    # Every color has two heavy stones, so the lightest full pick is over 3000 and the knapsack
    # is smaller than that: no valid pick exists.
    m = 50
    colors = [i % m + 1 for i in range(N)]
    weights = [rng.int(60, 100) for _ in range(N)]
    return {"m": m, "capacity": rng.int(2500, 2999), "weights": weights, "colors": colors}


def full_capacity(rng):
    # Every stone weighs 100 and the knapsack is at its largest allowed size.
    m = 20
    colors = [i % m + 1 for i in range(N)]
    return {"m": m, "capacity": 10_000, "weights": [100] * N, "colors": colors}
