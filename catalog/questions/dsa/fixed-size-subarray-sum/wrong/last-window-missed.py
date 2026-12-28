def has_window_with_sum(arr: list[int], k: int, target: int) -> bool:
    # Wrong on purpose: the loop stops one run early, so the final run is never checked.
    window = sum(arr[:k])
    for start in range(len(arr) - k):
        tested = window
        if tested == target:
            return True
        window += arr[start + k] - arr[start]
    return False
