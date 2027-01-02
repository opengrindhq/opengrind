def min_skips(dist, speed, hours_before):
    n = len(dist)
    # The clock is kept in units of 1/speed hour, so every reading is a whole number.
    limit = hours_before * speed
    UNREACHABLE = float("inf")
    # best[j]: the earliest clock reading after the roads so far, with exactly j rests skipped.
    best = [UNREACHABLE] * (n + 1)
    best[0] = 0
    for i, dist_i in enumerate(dist):
        is_last = i == n - 1
        upcoming = [UNREACHABLE] * (n + 1)
        for j in range(i + 1):
            if best[j] == UNREACHABLE:
                continue
            arrive = best[j] + dist_i
            # Rest until the next whole hour, unless this was the last road.
            rested = arrive if is_last else -(-arrive // speed) * speed
            upcoming[j] = min(upcoming[j], rested)
            upcoming[j + 1] = min(upcoming[j + 1], arrive)
        best = upcoming
    for j in range(n + 1):
        if best[j] <= limit:
            return j
    return -1
