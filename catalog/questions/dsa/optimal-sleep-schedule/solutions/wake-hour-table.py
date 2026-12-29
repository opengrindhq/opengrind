def max_good_wakeups(hours: int, low: int, high: int, sleeps: list[int]) -> int:
    # best[hour] is the most good wake-ups among the plans so far that end at this hour, or -1 if none does.
    best = [-1] * hours
    best[0] = 0
    for night in range(len(sleeps)):
        full = sleeps[night]
        before = best
        best = [-1] * hours
        for hour in range(hours):
            if before[hour] < 0:
                continue
            for sleep in (full, full - 1):
                wake = (hour + sleep) % hours
                gain = 1 if low <= wake <= high else 0
                total = before[hour] + gain
                held = best[wake]
                best[wake] = max(held, total)
    return max(best)
