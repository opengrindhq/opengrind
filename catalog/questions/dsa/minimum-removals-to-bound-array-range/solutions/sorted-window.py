def min_removals(arr: list[int], k: int) -> int:
    values = sorted(arr)
    n = len(values)
    best = 0
    right = 0
    for left in range(n):
        # right is one past the last value at most k above values[left].
        while right < n and values[right] - values[left] <= k:
            right += 1
        kept = right - left
        best = max(best, kept)
    return n - best
