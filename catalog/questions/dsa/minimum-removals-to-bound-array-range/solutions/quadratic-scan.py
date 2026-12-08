def min_removals(arr: list[int], k: int) -> int:
    values = sorted(arr)
    n = len(values)
    best = 0
    for left in range(n):
        for right in range(left, n):
            if values[right] - values[left] > k:
                break
            best = max(best, right - left + 1)
    return n - best
