def max_good_wakeups(hours: int, low: int, high: int, sleeps: list[int]) -> int:
    # best[w] = most good wake-ups so far if we wake at hour w today, or -1 if that hour is unreachable
    best = [-1] * hours
    best[0] = 0
    for a in sleeps:
        nxt = [-1] * hours
        for w in range(hours):
            if best[w] < 0:
                continue
            for s in (a, a - 1):
                nw = (w + s) % hours
                gain = 1 if low <= nw <= high else 0
                nxt[nw] = max(nxt[nw], best[w] + gain)
        best = nxt
    return max(best)
