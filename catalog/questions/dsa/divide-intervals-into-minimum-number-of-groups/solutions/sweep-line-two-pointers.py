def min_groups(intervals: list[list[int]]) -> int:
    starts = sorted(iv[0] for iv in intervals)
    ends = sorted(iv[1] for iv in intervals)
    n = len(intervals)
    s = 0
    e = 0
    cur = 0
    ans = 0
    while s < n:
        start, end = starts[s], ends[e]
        if start <= end:  # at a tie the start goes first
            cur += 1
            if cur > ans:
                ans = cur
            s += 1
        else:
            cur -= 1
            e += 1
    return ans
