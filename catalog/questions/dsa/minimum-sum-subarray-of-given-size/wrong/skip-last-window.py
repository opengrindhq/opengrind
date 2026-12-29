def min_window_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: the loop stops one step early, so the last group is never compared.
    first = sum(arr[:k])
    total = first
    best = first
    for i in range(k, len(arr) - 1):
        total += arr[i] - arr[i - k]
        best = min(best, total)
    return best
