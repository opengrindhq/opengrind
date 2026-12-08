"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def fifty_singles(rng):
    return {"ranges": [[i, i] for i in range(1, N + 1)], "left": 1, "right": N}


def fifty_with_gap(rng):
    # Forty-nine copies of [1, 1] and one [50, 50]: the values 2 to 49 are never covered.
    return {"ranges": [[1, 1] for _ in range(N - 1)] + [[N, N]], "left": 1, "right": N}


def random_ranges(rng):
    ranges = []
    for _ in range(N):
        start = rng.int(1, N)
        ranges.append([start, rng.int(start, N)])
    left = rng.int(1, 25)
    return {"ranges": ranges, "left": left, "right": rng.int(left, N)}


def tiled_ranges(rng):
    # Ten blocks of five values cover 1 to 50, padded with forty copies of [1, 1].
    return {"ranges": [[5 * i + 1, 5 * i + 5] for i in range(10)] + [[1, 1] for _ in range(40)], "left": 1, "right": N}
