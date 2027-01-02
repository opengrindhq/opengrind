# Wrong on purpose: an earlier interval that only touches the current start is kept, so touching pairs count.
def find_overlapping_pairs(intervals: list[list[int]]) -> list[list[int]]:
    order = sorted(range(len(intervals)), key=lambda i: intervals[i][0])
    active = []
    pairs = []
    for j in order:
        start = intervals[j][0]
        running = [k for k in active if intervals[k][1] >= start]
        for k in running:
            pairs.append([min(k, j), max(k, j)])
        active = running + [j]
    return pairs
