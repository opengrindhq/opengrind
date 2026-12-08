"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
MAX_COORD = 100_000


def _color(i, rng):
    # Distinct colors: each segment's color sits in its own block of 50,000 values.
    return i * 50_000 + rng.int(1, 49_999)


def random_segments(rng):
    segments = []
    for i in range(N):
        start = rng.int(1, MAX_COORD - 1)
        end = rng.int(start + 1, MAX_COORD)
        segments.append([start, end, _color(i, rng)])
    return {"segments": segments}


def dense_segments(rng):
    # Every segment lies in the first 200 positions, so many colors overlap at once.
    segments = []
    for i in range(N):
        start = rng.int(1, 199)
        end = rng.int(start + 1, 200)
        segments.append([start, end, _color(i, rng)])
    return {"segments": segments}


def nested_segments(rng):
    # Starts spread over the left half and ends packed near the far end, so most segments stay open together.
    segments = []
    for i in range(N):
        start = rng.int(1, 50_000)
        end = rng.int(99_000, MAX_COORD)
        segments.append([start, end, _color(i, rng)])
    return {"segments": segments}
