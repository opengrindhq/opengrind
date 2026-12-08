def min_window_sum(arr: list[int], k: int) -> int:
    total = sum(arr[:k])
    best = total
    for i in range(k, len(arr)):
        total += arr[i] - arr[i - k]
        best = min(best, total)
    return best
