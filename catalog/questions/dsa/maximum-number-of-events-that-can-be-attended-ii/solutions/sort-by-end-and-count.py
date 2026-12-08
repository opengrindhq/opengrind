import bisect


def max_value(events: list[list[int]], k: int) -> int:
    ordered = sorted(events, key=lambda e: e[1])
    n = len(ordered)
    ends = [end for _, end, _ in ordered]
    # The events that end before this one starts are exactly the first ones in the sorted order.
    before = [bisect.bisect_left(ends, start) for start, _, _ in ordered]
    prev = [0] * (n + 1)  # best total of the first i events, with one fewer event picked
    for _ in range(k):
        cur = [0] * (n + 1)
        for i, (_, _, value) in enumerate(ordered):
            cur[i + 1] = max(cur[i], value + prev[before[i]])
        prev = cur
    return prev[n]
