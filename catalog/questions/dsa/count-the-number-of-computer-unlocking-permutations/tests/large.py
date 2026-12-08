N = 100_000


def large_open(rng):
    values = [rng.int(2, 1_000_000_000) for _ in range(N - 1)]
    return {"complexity": [1] + values}


def large_blocked(rng):
    values = [rng.int(2, 1_000_000_000) for _ in range(N)]
    values[0] = 2
    values[N - 1] = 2
    return {"complexity": values}


def large_distinct(rng):
    values = list(range(2, N + 1))
    rng.shuffle(values)
    return {"complexity": [1] + values}
