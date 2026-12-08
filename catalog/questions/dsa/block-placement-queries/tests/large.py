"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 50_000
N = 150_000


def random_mix(rng):
    spots = rng.sample(range(1, LIMIT + 1), 45_000)
    queries = [[2, LIMIT, LIMIT]]
    for _ in range(N - 1):
        if spots and rng.int(1, 100) <= 30:
            queries.append([1, spots.pop()])
        else:
            queries.append([2, rng.int(1, LIMIT), rng.int(1, LIMIT)])
    return {"queries": queries}


def dense_obstacles(rng):
    queries = []
    for spot in range(1, LIMIT + 1):
        queries.append([1, spot])
        for _ in range(2):
            queries.append([2, rng.int(1, LIMIT), rng.int(1, 3)])
    return {"queries": queries}


def few_far_obstacles(rng):
    spots = rng.sample(range(LIMIT - 2000, LIMIT + 1), 1000)
    queries = [[1, spot] for spot in spots]
    while len(queries) < N:
        queries.append([2, rng.int(1, LIMIT), rng.int(1, LIMIT)])
    return {"queries": queries}
