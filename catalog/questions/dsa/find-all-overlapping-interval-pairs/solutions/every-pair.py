def find_overlapping_pairs(intervals: list[list[int]]) -> list[list[int]]:
    n = len(intervals)
    pairs = []
    for i in range(n):
        start, end = intervals[i]
        for j in range(i + 1, n):
            if intervals[j][0] < end and start < intervals[j][1]:
                pairs.append([i, j])
    return pairs
