def arrange_coins(n: int) -> int:
    # The answer is at most 65,535 for these limits, so searching up to 100,000 always covers it.
    low, high = 0, min(n, 100_000)
    while low < high:
        mid = (low + high + 1) // 2
        needed = mid * (mid + 1) // 2  # coins in rows 1 to mid
        if needed <= n:
            low = mid
        else:
            high = mid - 1
    return low
