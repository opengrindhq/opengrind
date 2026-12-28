def station_at_minutes(dwell: list[int], queries: list[int]) -> list[int]:
    n = len(dwell)
    stations = list(range(1, n + 1)) + list(range(n, 0, -1))  # the stops of one loop: out, then back
    starts = [0]  # starts[i] is the minute stop i begins
    for station in stations:
        start = starts[-1]
        wait = dwell[station - 1]
        starts.append(start + wait)  # the next stop begins when this one ends
    loop = starts[-1]

    answers = []
    for q in queries:
        t = q % loop  # the minute within its loop
        # Stop lo begins at or before minute t. Every stop after hi begins later than t.
        lo, hi = 0, 2 * n
        while lo < hi:
            mid = (lo + hi + 1) // 2
            if starts[mid] <= t:
                lo = mid
            else:
                hi = mid - 1
        answers.append(stations[lo])
    return answers
