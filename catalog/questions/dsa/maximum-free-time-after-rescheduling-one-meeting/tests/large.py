"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_scattered(rng):
    # Each meeting waits a random short while, then runs for a random length, so free time is scattered.
    start, end, t = [], [], 0
    for _ in range(N):
        s = t + rng.int(0, 2000)
        e = s + rng.int(1, 3000)
        start.append(s)
        end.append(e)
        t = e
    return {"event_time": 1_000_000_000, "start_time": start, "end_time": end}


def long_one_break(rng):
    # Meetings run back to back, except for one long break in the middle.
    start, end, t = [], [], 0
    for i in range(N):
        s = t + (50_000 if i == N // 2 else 0)
        e = s + rng.int(1, 9000)
        start.append(s)
        end.append(e)
        t = e
    return {"event_time": 1_000_000_000, "start_time": start, "end_time": end}


def long_even_spacing(rng):
    # Every meeting lasts one unit and is followed by a gap of 9,998 units, with the event at its limit.
    start = [i * 9_999 for i in range(N)]
    end = [s + 1 for s in start]
    return {"event_time": 1_000_000_000, "start_time": start, "end_time": end}
