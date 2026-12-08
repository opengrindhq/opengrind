from bisect import bisect_right


def max_weight(intervals):
    # Wrong on purpose: an entry that ends exactly where another starts is treated as not overlapping it.
    items = sorted(intervals, key=lambda it: it[1])
    ends = [it[1] for it in items]
    n = len(items)
    previous = [bisect_right(ends, it[0]) for it in items]
    best = [0] * (n + 1)
    for _ in range(4):
        cur = [0] * (n + 1)
        for i in range(n):
            cur[i + 1] = max(cur[i], items[i][2] + best[previous[i]])
        best = cur
    return best[n]
