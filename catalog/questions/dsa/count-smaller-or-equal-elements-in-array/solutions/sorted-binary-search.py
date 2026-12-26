def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    sorted_b = sorted(b)
    result = []
    for x in a:
        # The count for x is always between lo and hi.
        lo, hi = 0, len(sorted_b)
        while lo < hi:
            mid = (lo + hi) // 2
            value = sorted_b[mid]
            if value <= x:
                lo = mid + 1
            else:
                hi = mid
        count = lo
        result.append(count)
    return result
