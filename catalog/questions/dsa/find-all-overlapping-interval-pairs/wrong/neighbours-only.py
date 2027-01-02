# Wrong on purpose: each interval is compared only with the one that starts just before it, so a long one is forgotten.
def find_overlapping_pairs(intervals: list[list[int]]) -> list[list[int]]:
    order = sorted(range(len(intervals)), key=lambda i: intervals[i][0])
    pairs = []
    for p in range(1, len(order)):
        k, j = order[p - 1], order[p]
        if intervals[k][1] > intervals[j][0]:
            pairs.append([min(k, j), max(k, j)])
    return pairs
