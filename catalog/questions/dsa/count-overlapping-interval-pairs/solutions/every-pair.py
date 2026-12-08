def count_overlapping_pairs(start: list[int], end: list[int]) -> int:
    n = len(start)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            if max(start[i], start[j]) <= min(end[i], end[j]):
                count += 1
    return count
