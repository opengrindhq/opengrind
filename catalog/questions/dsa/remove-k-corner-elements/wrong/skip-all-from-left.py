def max_remaining_sum(arr: list[int], k: int) -> int:
    keep = len(arr) - k
    window = sum(arr[:keep])
    best = window
    # Wrong on purpose: the loop stops one split early, so taking all K from the front is never tried.
    for start in range(1, k):
        window += arr[start + keep - 1] - arr[start - 1]
        best = max(best, window)
    return best
