def min_removals(arr: list[int], k: int) -> int:
    values = sorted(arr)
    n = len(values)
    best = 0
    right = 0
    for left in range(n):
        # right is one past the last value that still fits with values[left].
        while right < n and values[right] - values[left] <= k:
            right += 1
        best = max(best, right - left)
    return n - best
