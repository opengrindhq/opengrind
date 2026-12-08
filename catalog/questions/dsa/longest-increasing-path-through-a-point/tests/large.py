"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100000


def small_random(rng):
    n = rng.int(1, 8)
    cells = [(x, y) for x in range(11) for y in range(11)]
    picks = rng.sample(cells, n)
    return {"coordinates": [[x, y] for x, y in picks], "k": rng.int(0, n - 1)}


def max_random(rng):
    seen = set()
    coordinates = []
    while len(coordinates) < N:
        point = (rng.int(0, 10**9), rng.int(0, 10**9))
        if point not in seen:
            seen.add(point)
            coordinates.append([point[0], point[1]])
    return {"coordinates": coordinates, "k": rng.int(0, N - 1)}


def max_staircase(rng):
    # Every point rises in both x and y, so the whole set is one path.
    coordinates = [[i * 10000, i * 10000] for i in range(N)]
    return {"coordinates": coordinates, "k": 50000}


def max_falling(rng):
    # Every point is higher on the left and lower on the right, so no path has two points.
    coordinates = [[i * 10000, 10**9 - i * 10000] for i in range(N)]
    return {"coordinates": coordinates, "k": 12345}
