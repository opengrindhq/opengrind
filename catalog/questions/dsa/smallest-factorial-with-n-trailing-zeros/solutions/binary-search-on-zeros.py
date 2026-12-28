def trailing_zeros(m: int) -> int:
    count = 0
    power = 5
    while power <= m:
        count += m // power  # the numbers up to m that hold one more 5
        power *= 5
    return count


def smallest_factorial(n: int) -> int:
    lo, hi = 1, 5 * n + 5
    while lo < hi:
        mid = (lo + hi) // 2
        zeros = trailing_zeros(mid)
        if zeros >= n:
            hi = mid  # enough: mid may be the answer, anything larger is not
        else:
            lo = mid + 1  # too few: mid and everything smaller are out
    return lo
