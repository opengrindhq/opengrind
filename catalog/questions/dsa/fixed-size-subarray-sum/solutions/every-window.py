def has_window_with_sum(arr: list[int], k: int, target: int) -> bool:
    for start in range(len(arr) - k + 1):
        if sum(arr[start:start + k]) == target:
            return True
    return False
