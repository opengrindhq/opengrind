def max_consistent_segment(arr: list[int]) -> int:
    counts: dict[int, int] = {}
    left = 0
    most = 0
    best = 0
    for right, x in enumerate(arr):
        counts[x] = counts.get(x, 0) + 1
        most = max(most, counts[x])
        if right - left + 1 - most > 1:
            counts[arr[left]] -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
