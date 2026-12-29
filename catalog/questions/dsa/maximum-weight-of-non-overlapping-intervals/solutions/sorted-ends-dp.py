from bisect import bisect_left


def max_weight(intervals):
    items = sorted(intervals, key=lambda it: it[1])
    ends = [it[1] for it in items]
    n = len(items)
    # before[i]: how many intervals end before item i starts. They are the first ones in the sorted order.
    before = []
    for start, end, weight in items:
        count = bisect_left(ends, start)
        before.append(count)
    # best[j]: the most weight from the first j items, with the picks allowed so far.
    best = [0] * (n + 1)
    for picks in range(1, 5):
        cur = [0] * (n + 1)
        # take[i]: the most weight when item i is the last pick, so the others end before it starts.
        take = [items[i][2] + best[before[i]] for i in range(n)]
        for i in range(n):
            cur[i + 1] = max(cur[i], take[i])
        best = cur
    return best[n]
