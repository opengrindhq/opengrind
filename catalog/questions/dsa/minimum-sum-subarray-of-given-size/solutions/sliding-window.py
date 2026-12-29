def min_window_sum(arr: list[int], k: int) -> int:
    first = sum(arr[j] for j in range(k))  # the only group added up in full
    total = first
    best = first
    for i in range(k, len(arr)):
        entering = arr[i]
        leaving = arr[i - k]
        total += entering - leaving
        best = min(best, total)
    return best
