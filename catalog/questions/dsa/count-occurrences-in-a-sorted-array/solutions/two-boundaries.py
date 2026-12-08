def count_occurrences(arr: list[int], target: int) -> int:
    def first_at_least(v: int) -> int:
        lo, hi = 0, len(arr)
        while lo < hi:
            mid = (lo + hi) // 2
            if arr[mid] < v:
                lo = mid + 1
            else:
                hi = mid
        return lo

    # Positions from the first copy up to the first value past the copies.
    return first_at_least(target + 1) - first_at_least(target)
