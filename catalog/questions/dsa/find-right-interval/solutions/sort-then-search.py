def find_right_interval(intervals):
    n = len(intervals)
    # Sort the starts once, remembering which interval each one came from.
    order = sorted(range(n), key=lambda k: intervals[k][0])
    starts = [intervals[k][0] for k in order]
    answer = []
    for i, (_, end) in enumerate(intervals):
        # Binary search for the first start at or after this end.
        lo, hi = 0, n
        while lo < hi:
            mid = (lo + hi) // 2
            start = starts[mid]
            if start < end:
                lo = mid + 1
            else:
                hi = mid
        answer.append(order[lo] if lo < n else -1)
    return answer
