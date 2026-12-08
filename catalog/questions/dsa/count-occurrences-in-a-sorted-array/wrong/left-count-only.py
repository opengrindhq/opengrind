def count_occurrences(arr: list[int], target: int) -> int:
    # Wrong on purpose: assumes every copy of the target runs to the end of the array.
    lo, hi = 0, len(arr)
    while lo < hi:
        mid = (lo + hi) // 2
        if arr[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    if lo < len(arr) and arr[lo] == target:
        return len(arr) - lo
    return 0
