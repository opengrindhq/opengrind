def exact_active_windows(meetings: list[list[int]], x: int) -> list[list[int]]:
    deltas = {}
    for start, end in meetings:
        deltas[start] = deltas.get(start, 0) + 1
        deltas[end] = deltas.get(end, 0) - 1
    times = sorted(deltas)
    result = []
    count = 0
    for i in range(len(times) - 1):
        t = times[i]
        count += deltas[t]
        if count == x:
            nxt = times[i + 1]
            if result and result[-1][1] == t:
                result[-1][1] = nxt
            else:
                result.append([t, nxt])
    return result
