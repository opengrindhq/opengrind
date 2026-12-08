def max_events(events: list[list[int]]) -> int:
    used = [False] * len(events)
    last_day = max(end for _, end in events)
    attended = 0
    for day in range(1, last_day + 1):
        best = -1
        for i, (start, end) in enumerate(events):
            if not used[i] and start <= day <= end and (best == -1 or end < events[best][1]):
                best = i
        if best != -1:
            used[best] = True
            attended += 1
    return attended
