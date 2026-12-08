"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 10**9


def scattered_points(rng, count):
    points = set()
    while len(points) < count:
        points.add(rng.int(1, LIMIT))
    return sorted(points)


def random_stretches(rng):
    # Stretches spread over the whole line, listed in a random order.
    points = scattered_points(rng, 2 * N)
    stretches = [[points[2 * i], points[2 * i + 1], rng.int(1, 1000)] for i in range(N)]
    rng.shuffle(stretches)
    return {"coins": stretches, "k": rng.int(1, 10**6)}


def dense_line(rng):
    # Short stretches packed close together, so many runs overlap several stretches.
    stretches = []
    position = 1
    for _ in range(N):
        length = rng.int(1, 3)
        stretches.append([position, position + length - 1, rng.int(1, 1000)])
        position += length + rng.int(0, 1)
    return {"coins": stretches, "k": rng.int(1000, 5000)}


def huge_k(rng):
    # Every bag holds the most coins, and k spans the whole line: the answer overflows 32 bits.
    points = scattered_points(rng, 2 * N)
    stretches = [[points[2 * i], points[2 * i + 1], 1000] for i in range(N)]
    return {"coins": stretches, "k": 10**9}
