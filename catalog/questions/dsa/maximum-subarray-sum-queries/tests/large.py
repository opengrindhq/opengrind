# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.

N = 100_000
Q = 100_000


def random_queries(rng):
    arr = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    queries = []
    for _ in range(Q):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        queries.append([min(a, b), max(a, b)])
    return {'arr': arr, 'queries': queries}


def wide_queries(rng):
    # Small values, and every range is long: the start is near the front and the end near the back.
    arr = [rng.int(-10_000, 10_000) for _ in range(N)]
    queries = []
    for _ in range(Q):
        queries.append([rng.int(0, 10), rng.int(N - 11, N - 1)])
    return {'arr': arr, 'queries': queries}


def extreme_values(rng):
    # Every value sits at one of the two limits, so sums of many values pass 32 bits.
    arr = []
    for _ in range(N):
        arr.append(1_000_000_000 if rng.int(0, 1) == 1 else -1_000_000_000)
    queries = []
    for _ in range(Q):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        queries.append([min(a, b), max(a, b)])
    return {'arr': arr, 'queries': queries}
