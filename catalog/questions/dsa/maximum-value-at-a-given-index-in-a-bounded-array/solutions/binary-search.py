def max_value(n: int, index: int, max_sum: int) -> int:
    def min_sum(v: int) -> int:  # the smallest total with v at index
        total = v

        left_count = index
        if v - 1 >= left_count:
            total += (v - 1 + v - left_count) * left_count // 2
        else:
            ones = left_count - (v - 1)
            total += v * (v - 1) // 2 + ones

        right_count = n - 1 - index
        if v - 1 >= right_count:
            total += (v - 1 + v - right_count) * right_count // 2
        else:
            ones = right_count - (v - 1)
            total += v * (v - 1) // 2 + ones

        return total

    lo = 1
    hi = max_sum
    ans = 1
    while lo <= hi:
        mid = (lo + hi) // 2
        needed = min_sum(mid)
        if needed <= max_sum:
            ans = mid
            lo = mid + 1
        else:
            hi = mid - 1
    return ans
