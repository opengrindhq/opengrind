from math import gcd


def minimize_set(divisor1: int, divisor2: int, unique_cnt1: int, unique_cnt2: int) -> int:
    # Wrong on purpose: checks only the combined count, never each list on its own.
    lcm = divisor1 * divisor2 // gcd(divisor1, divisor2)
    lo, hi = 1, 2 * (unique_cnt1 + unique_cnt2)
    while lo < hi:
        mid = (lo + hi) // 2
        if mid - mid // lcm >= unique_cnt1 + unique_cnt2:
            hi = mid
        else:
            lo = mid + 1
    return lo
