def find_kth_positive(arr: list[int], k: int) -> int:
    lo, hi = 0, len(arr)
    while lo < hi:
        mid = (lo + hi) // 2
        # From 1 to value there are value numbers, and listed of them are in arr.
        value = arr[mid]
        listed = mid + 1
        missing = value - listed
        if missing < k:
            lo = mid + 1
        else:
            hi = mid
    # Up to the answer there are k missing numbers and lo listed ones.
    answer = k + lo
    return answer
