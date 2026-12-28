from bisect import bisect_left


def station_at_minutes(dwell: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: finds the first start at or after the minute, then steps back one stop.
    n = len(dwell)
    stations = list(range(1, n + 1)) + list(range(n, 0, -1))
    durations = dwell + dwell[::-1]
    starts = [0]
    for d in durations:
        starts.append(starts[-1] + d)
    loop = starts[-1]
    answers = []
    for i, q in enumerate(queries):
        t = q % loop
        stop = bisect_left(starts, t) - 1
        answers.append(stations[stop])
    return answers
