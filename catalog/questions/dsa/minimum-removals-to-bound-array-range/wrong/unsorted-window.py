def min_removals(arr: list[int], k: int) -> int:
    # Wrong on purpose: treats neighbours in the original order as the only possible runs.
    n = len(arr)
    best = 0
    for left in range(n):
        low = high = arr[left]
        for right in range(left, n):
            low = min(low, arr[right])
            high = max(high, arr[right])
            if high - low > k:
                break
            best = max(best, right - left + 1)
    return n - best
