# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_queries(rng):
    queries = []
    for _ in range(100):
        a = rng.int(1, 8000)
        b = rng.int(1, 8000)
        if a > b:
            a, b = b, a
        queries.append([a, b])
    return {'queries': queries}


def full_range(rng):
    # Every query spans the whole table: the same work repeated 100 times.
    return {'queries': [[1, 8000] for _ in range(100)]}


def dense_windows(rng):
    # Short windows scattered across the table.
    queries = []
    for _ in range(100):
        left = rng.int(1, 7920)
        queries.append([left, left + rng.int(0, 80)])
    return {'queries': queries}
