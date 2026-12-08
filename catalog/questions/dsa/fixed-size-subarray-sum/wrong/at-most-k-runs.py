def has_window_with_sum(arr: list[int], k: int, target: int) -> bool:
    # Wrong on purpose: accepts any run of up to k elements, not only runs of exactly k.
    for start in range(len(arr)):
        total = 0
        for end in range(start, min(len(arr), start + k)):
            total += arr[end]
            if total == target:
                return True
    return False
