def min_removals(arr: list[int], k: int) -> int:
    # Wrong on purpose: only tries runs of neighbours in the order given.
    n = len(arr)
    best = 0
    for left in range(n):
        low = high = arr[left]
        for right in range(left, n):
            low = min(low, arr[right])
            high = max(high, arr[right])
            if high - low > k:
                break
            kept = right - left + 1
            best = max(best, kept)
    return n - best
