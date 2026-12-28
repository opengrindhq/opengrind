def has_window_with_sum(arr: list[int], k: int, target: int) -> bool:
    first = sum(arr[:k])  # the only run added up in full
    if first == target:
        return True
    window = first
    for end in range(k, len(arr)):
        entering = arr[end]
        leaving = arr[end - k]
        window += entering - leaving
        if window == target:
            return True
    return False
