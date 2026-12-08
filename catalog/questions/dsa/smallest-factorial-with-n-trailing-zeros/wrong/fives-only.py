def smallest_factorial(n: int) -> int:
    # Wrong on purpose: counts only the multiples of 5, forgetting the extra zeros from 25, 125 and so on.
    lo, hi = 1, 5 * n + 5
    while lo < hi:
        mid = (lo + hi) // 2
        if mid // 5 >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
