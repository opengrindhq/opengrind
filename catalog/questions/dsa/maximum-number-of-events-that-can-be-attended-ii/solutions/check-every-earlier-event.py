def max_value(events: list[list[int]], k: int) -> int:
    ordered = sorted(events, key=lambda e: e[1])
    n = len(ordered)
    prev = [0] * (n + 1)  # best totals with one fewer event picked
    for _ in range(k):
        cur = [0] * (n + 1)
        for i in range(n):
            start, _, value = ordered[i]
            best = max(cur[i], value)  # this event alone, or the best so far
            for j in range(i):
                if ordered[j][1] < start:
                    best = max(best, value + prev[j + 1])
            cur[i + 1] = best
        prev = cur
    return prev[n]
