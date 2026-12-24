import bisect


def max_value(events: list[list[int]], k: int) -> int:
    ordered = sorted(events, key=lambda e: e[1])
    n = len(ordered)
    ends = [e[1] for e in ordered]
    # The events that end before this one starts are exactly the first ones in the sorted order.
    before = [bisect.bisect_left(ends, e[0]) for e in ordered]
    prev = [0] * (n + 1)  # prev[b]: best total from the first b events, with one fewer pick
    for count in range(1, k + 1):
        cur = [0] * (n + 1)
        for i in range(n):
            start, end, value = ordered[i]
            box = before[i]
            earlier = prev[box]  # best total that can come before this event
            take = value + earlier
            skip = cur[i]
            cur[i + 1] = max(take, skip)
        prev = cur
    return prev[n]
