def has_window_with_sum(arr: list[int], k: int, target: int) -> bool:
    for start in range(len(arr) - k + 1):
        total = sum(arr[start:start + k])  # every number of this run, from scratch
        if total == target:
            return True
    return False
