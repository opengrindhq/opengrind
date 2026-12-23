def count_occurrences(arr: list[int], target: int) -> int:
    def first_at_least(x: int) -> int:
        # The first position whose value is at least x, or len(arr) if there is none.
        lo, hi = 0, len(arr)
        while lo < hi:
            mid = (lo + hi) // 2
            value = arr[mid]
            if value < x:
                lo = mid + 1
            else:
                hi = mid
        return lo

    start = first_at_least(target)    # how many values are below target
    end = first_at_least(target + 1)  # how many values are target or less
    return end - start
