def min_window_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: the loop stops one step early, so the last group is never compared.
    total = sum(arr[:k])
    best = total
    for i in range(k, len(arr) - 1):
        total += arr[i] - arr[i - k]
        best = min(best, total)
    return best
