"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LIMIT = 1_000_000


def random_day(rng):
    out = []
    for _ in range(N):
        s = rng.int(0, LIMIT - 1)
        out.append([s, rng.int(s + 1, LIMIT)])
    return {"intervals": out}


def stacked_all(rng):
    # Every meeting covers the middle of the day, so the answer is the number of meetings.
    return {"intervals": [[i, LIMIT - i] for i in range(N)]}


def back_to_back(rng):
    # Meetings that only touch, shuffled, so the answer is one room and the order is not sorted.
    out = [[i * 100, i * 100 + 100] for i in range(N)]
    rng.shuffle(out)
    return {"intervals": out}
