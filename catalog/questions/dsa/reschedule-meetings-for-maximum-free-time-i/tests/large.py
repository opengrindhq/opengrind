"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_meetings(rng):
    # Gaps and lengths are random; the event ends a little after the last meeting.
    start, end, t = [], [], 0
    for _ in range(N):
        t += rng.int(0, 8000)
        start.append(t)
        t += rng.int(1, 8000)
        end.append(t)
    return {"event_time": t + rng.int(0, 1000), "k": rng.int(1, N), "start_time": start, "end_time": end}


def rising_meetings(rng):
    # Each gap is longer than the one before (in blocks), so the best stretch is far from the start.
    start, end, t = [], [], 0
    for i in range(N):
        t += i // 20
        start.append(t)
        t += 1
        end.append(t)
    return {"event_time": t + 1000, "k": rng.int(2, 3000), "start_time": start, "end_time": end}


def dense_meetings(rng):
    # Back-to-back meetings of length 10,000 that fill the event up to its limit, 10^9.
    start = [i * 10_000 for i in range(N)]
    end = [i * 10_000 + 10_000 for i in range(N)]
    return {"event_time": 1_000_000_000, "k": rng.int(1, N), "start_time": start, "end_time": end}
