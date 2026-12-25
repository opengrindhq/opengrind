def max_value(events: list[list[int]], k: int) -> int:
    ordered = sorted(events, key=lambda e: e[1])
    n = len(ordered)
    prev = [0] * (n + 1)  # prev[b]: best total from the first b events, with one fewer pick
    for count in range(1, k + 1):
        cur = [0] * (n + 1)
        for i in range(n):
            start, end, value = ordered[i]
            box = 0  # box 0 is no events, so this event would stand alone
            for j in range(i):
                if ordered[j][1] < start and prev[j + 1] >= prev[box]:
                    box = j + 1
            earlier = prev[box]  # best total that can come before this event
            take = value + earlier
            skip = cur[i]
            cur[i + 1] = max(take, skip)
        prev = cur
    return prev[n]
