"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_day(rng):
    meetings = []
    for _ in range(N):
        start = rng.int(0, 1438)
        meetings.append([start, start + rng.int(1, min(30, 1440 - start))])
    return {"intervals": meetings, "duration": rng.int(1, 60)}


def sparse_day(rng):
    # One-minute meetings, many sharing a start: lots of duplicates, and in practice every minute ends up busy.
    meetings = []
    for _ in range(N):
        start = rng.int(0, 1439)
        meetings.append([start, start + 1])
    return {"intervals": meetings, "duration": 2}


def covered_day(rng):
    # Every minute from 0 to 1440 is busy, in shuffled order, so no gap of even one minute exists.
    meetings = [[m, m + 1] for m in range(1440)]
    rng.shuffle(meetings)
    return {"intervals": meetings, "duration": 1}
