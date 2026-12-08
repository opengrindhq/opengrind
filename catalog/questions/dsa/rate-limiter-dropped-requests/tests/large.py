"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def burst_row(rng):
    times = []
    t = 0
    for _ in range(N):
        t += rng.int(0, 3)
        times.append(t)
    return {"timestamps": times}


def spread_row(rng):
    times = []
    t = 0
    for _ in range(N):
        t += rng.int(0, 10_000)
        times.append(t)
    return {"timestamps": times}


def one_second_row(rng):
    return {"timestamps": [1_000_000_000] * N}


def minute_edge(rng):
    return {"timestamps": list(range(61)) + [60]}
