def max_remaining_sum(arr: list[int], k: int) -> int:
    keep = len(arr) - k
    window = sum(arr[:keep])
    best = window
    for a in range(1, k + 1):
        window += arr[a + keep - 1] - arr[a - 1]
        best = max(best, window)
    return best
