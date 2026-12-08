from bisect import bisect_left


def max_weight(intervals):
    items = sorted(intervals, key=lambda it: it[1])
    ends = [it[1] for it in items]
    n = len(items)
    # previous[i] counts the intervals that end before interval i starts. They come first in the sorted
    # order and are the only ones that can be picked together with interval i.
    previous = [bisect_left(ends, it[0]) for it in items]
    # best[j] is the most weight from at most `picks` entries among the first j sorted intervals.
    best = [0] * (n + 1)
    for _ in range(4):
        cur = [0] * (n + 1)
        for i in range(n):
            cur[i + 1] = max(cur[i], items[i][2] + best[previous[i]])
        best = cur
    return best[n]
