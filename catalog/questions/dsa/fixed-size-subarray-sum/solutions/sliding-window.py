def has_window_with_sum(arr: list[int], k: int, target: int) -> bool:
    window = sum(arr[:k])
    if window == target:
        return True
    for end in range(k, len(arr)):
        window += arr[end] - arr[end - k]
        if window == target:
            return True
    return False
