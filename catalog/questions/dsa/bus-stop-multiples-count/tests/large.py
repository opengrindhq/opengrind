N = 100_000


def random_row(rng):
    buses = [0] * (N + 1)
    for j in range(1, N + 1):
        buses[j] = rng.int(0, 10_000)
    stops = [0] * (N + 1)
    for j in range(1, N + 1):
        b = buses[j]
        for m in range(j, N + 1, j):
            stops[m] += b
    return {"stops": stops[1:]}


def sparse_row(rng):
    buses = [0] * (N + 1)
    for j in range(1, N + 1):
        if rng.int(0, 9) == 0:
            buses[j] = rng.int(0, 10_000)
    stops = [0] * (N + 1)
    for j in range(1, N + 1):
        b = buses[j]
        for m in range(j, N + 1, j):
            stops[m] += b
    return {"stops": stops[1:]}


def full_row(rng):
    # Only stop 1 starts buses, so every stop holds the largest count.
    return {"stops": [1_000_000_000] * N}
