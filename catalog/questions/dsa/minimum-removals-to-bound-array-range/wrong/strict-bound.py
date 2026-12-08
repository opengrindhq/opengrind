def min_removals(arr: list[int], k: int) -> int:
    # Wrong on purpose: the bound is strict, so a gap exactly equal to k is refused.
    # Each start keeps at least itself, so a single value always counts.
    values = sorted(arr)
    n = len(values)
    best = 0
    right = 0
    for left in range(n):
        right = max(right, left + 1)
        while right < n and values[right] - values[left] < k:
            right += 1
        best = max(best, right - left)
    return n - best
