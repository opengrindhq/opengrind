# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 10_000
Q = 10_000


def random_queries(rng):
    times = [rng.int(1, 999_999_999) for _ in range(N)]
    queries = []
    for _ in range(Q):
        left = rng.int(0, N - 1)
        right = rng.int(left, N - 1)
        queries.append([left, right])
    return {"finish_times": times, "queries": queries}


def rising_queries(rng):
    # Values rise steadily; ranges always cross the middle.
    times = [1 + i * 99_999 for i in range(N)]
    queries = []
    for _ in range(Q):
        queries.append([rng.int(0, N // 2), rng.int(N // 2, N - 1)])
    return {"finish_times": times, "queries": queries}


def big_values(rng):
    # The largest allowed value appears at index 0; the rest sit just below it.
    times = [999_999_999] + [999_999_999 - rng.int(0, 1_000) for _ in range(N - 1)]
    queries = []
    for _ in range(Q):
        queries.append([rng.int(0, 100), rng.int(N - 100, N - 1)])
    return {"finish_times": times, "queries": queries}
