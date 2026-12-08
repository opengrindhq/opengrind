from bisect import bisect_right


def station_at_minutes(dwell: list[int], queries: list[int]) -> list[int]:
    n = len(dwell)
    stations = list(range(1, n + 1)) + list(range(n, 0, -1))
    durations = dwell + dwell[::-1]
    starts = [0]
    for d in durations:
        starts.append(starts[-1] + d)
    loop = starts[-1]
    answers = []
    for q in queries:
        stop = bisect_right(starts, q % loop) - 1
        answers.append(stations[stop])
    return answers
