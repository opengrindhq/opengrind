def exact_active_windows(meetings: list[list[int]], x: int) -> list[list[int]]:
    moments = set()
    for start, end in meetings:
        moments.add(start)
        moments.add(end)
    times = sorted(moments)
    result = []
    for i in range(len(times) - 1):
        t = times[i]
        nxt = times[i + 1]
        count = 0
        for start, end in meetings:
            if start <= t < end:
                count += 1
        if count == x:
            if result and result[-1][1] == t:
                result[-1][1] = nxt
            else:
                result.append([t, nxt])
    return result
