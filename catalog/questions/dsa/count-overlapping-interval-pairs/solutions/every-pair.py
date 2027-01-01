def count_overlapping_pairs(start: list[int], end: list[int]) -> int:
    n = len(start)
    count = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            later_start = max(start[i], start[j])
            earlier_end = min(end[i], end[j])
            if later_start <= earlier_end:
                count += 1
    return count
