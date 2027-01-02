def exact_active_windows(meetings: list[list[int]], x: int) -> list[list[int]]:
    # Wrong on purpose: reports each piece with count x separately, even when two pieces touch.
    deltas = {}
    for start, end in meetings:
        deltas[start] = deltas.get(start, 0) + 1
        deltas[end] = deltas.get(end, 0) - 1
    times = sorted(deltas)
    result = []
    count = 0
    for i in range(len(times) - 1):
        t = times[i]
        nxt = times[i + 1]
        count += deltas[t]
        if count == x:
            result.append([t, nxt])
    return result
