def max_value(n: int, index: int, max_sum: int) -> int:
    def min_sum(v: int) -> int:
        total = v
        lc = index
        if v - 1 >= lc:
            total += (v - 1 + v - lc) * lc // 2
        else:
            # Bug: fails to add the trailing 1s for remaining positions
            total += v * (v - 1) // 2

        rc = n - 1 - index
        if v - 1 >= rc:
            total += (v - 1 + v - rc) * rc // 2
        else:
            # Bug: fails to add the trailing 1s for remaining positions
            total += v * (v - 1) // 2

        return total

    lo = 1
    hi = max_sum
    ans = 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if min_sum(mid) <= max_sum:
            ans = mid
            lo = mid + 1
        else:
            hi = mid - 1
    return ans
