def min_window_sum(arr: list[int], k: int) -> int:
    return min(sum(arr[i:i + k]) for i in range(len(arr) - k + 1))
