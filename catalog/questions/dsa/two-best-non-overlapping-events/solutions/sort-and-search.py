from bisect import bisect_right


def max_two_events(events):
    by_start = sorted(events)
    starts = [e[0] for e in by_start]
    n = len(by_start)

    # best[i] is the largest value among events i and later in the sorted list.
    best = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        value = by_start[i][2]
        later = best[i + 1]
        best[i] = max(value, later)

    answer = best[0]
    for i in range(n):
        _, end, value = by_start[i]
        # First event that starts strictly after this one ends.
        nxt = bisect_right(starts, end)
        later = best[nxt]
        total = value + later
        answer = max(answer, total)
    return answer
