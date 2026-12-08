import bisect


def max_value(events: list[list[int]], k: int) -> int:
    # Wrong on purpose: an event may start on the day an earlier event ends.
    ordered = sorted(events, key=lambda e: e[1])
    n = len(ordered)
    ends = [end for _, end, _ in ordered]
    before = [bisect.bisect_right(ends, start) for start, _, _ in ordered]
    prev = [0] * (n + 1)
    for _ in range(k):
        cur = [0] * (n + 1)
        for i, (_, _, value) in enumerate(ordered):
            cur[i + 1] = max(cur[i], value + prev[before[i]])
        prev = cur
    return prev[n]
