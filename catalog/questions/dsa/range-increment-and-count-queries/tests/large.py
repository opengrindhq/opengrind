# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_row(rng):
    # Random operations over random spans: the simulation is far too slow here.
    ranges = []
    for _ in range(100_000):
        left = rng.int(0, N - 1)
        right = rng.int(left, N - 1)
        ranges.append([left, right])
    queries = [rng.int(0, 100_000) for _ in range(100_000)]
    return {"n": N, "ranges": ranges, "queries": queries}


def full_row(rng):
    # Every operation covers the whole row, so every box ends at the largest possible count.
    ranges = [[0, N - 1] for _ in range(100_000)]
    queries = [100_000, 99_999, 50_000, 1, 0]
    return {"n": N, "ranges": ranges, "queries": queries}


def single_steps(rng):
    # One-box operations at random spots, asked about small thresholds.
    ranges = []
    for _ in range(100_000):
        spot = rng.int(0, N - 1)
        ranges.append([spot, spot])
    queries = [rng.int(0, 5) for _ in range(100_000)]
    return {"n": N, "ranges": ranges, "queries": queries}
