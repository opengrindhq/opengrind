"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_meetings(rng):
    starts, ends = [], []
    for _ in range(N):
        a = rng.int(0, 99_999)
        starts.append(a)
        ends.append(rng.int(a + 1, 100_000))
    return {"starts": starts, "ends": ends}


def touch_chain(rng):
    # Each meeting ends exactly when the next one starts.
    return {"starts": [i for i in range(N)], "ends": [i + 1 for i in range(N)]}


def long_meetings(rng):
    # Every meeting starts in the first half of the day and ends in the second.
    starts = [rng.int(0, 50_000) for _ in range(N)]
    ends = [rng.int(50_001, 100_000) for _ in range(N)]
    return {"starts": starts, "ends": ends}
