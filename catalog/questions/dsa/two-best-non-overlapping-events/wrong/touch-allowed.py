from bisect import bisect_left


def max_two_events(events):
    # Wrong on purpose: treats an event that starts exactly when another ends as compatible with it.
    by_start = sorted(events)
    starts = [e[0] for e in by_start]
    n = len(by_start)
    best = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        best[i] = max(best[i + 1], by_start[i][2])
    answer = best[0]
    for _, end, value in by_start:
        nxt = bisect_left(starts, end)
        answer = max(answer, value + best[nxt])
    return answer
