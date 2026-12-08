def divide_chocolates(arr: list[int], k: int) -> int:
    # Wrong on purpose: accepts K pieces instead of K plus 1.
    def enough(target: int) -> bool:
        pieces = 0
        run = 0
        for x in arr:
            run += x
            if run >= target:
                pieces += 1
                run = 0
        return pieces >= k

    lo, hi = min(arr), sum(arr)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if enough(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
