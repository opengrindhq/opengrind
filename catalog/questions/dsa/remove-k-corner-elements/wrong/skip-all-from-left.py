def max_remaining_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: the loop stops one split early, so taking all K from the front is never tried.
    keep = len(arr) - k
    window = sum(arr[:keep])
    best = window
    for a in range(1, k):
        window += arr[a + keep - 1] - arr[a - 1]
        best = max(best, window)
    return best
