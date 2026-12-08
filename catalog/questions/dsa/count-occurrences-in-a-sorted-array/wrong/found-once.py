def count_occurrences(arr: list[int], target: int) -> int:
    # Wrong on purpose: returns as soon as one copy is found.
    lo, hi = 0, len(arr) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if arr[mid] == target:
            return 1
        if arr[mid] < target:
            lo = mid + 1
        else:
            hi = mid - 1
    return 0
