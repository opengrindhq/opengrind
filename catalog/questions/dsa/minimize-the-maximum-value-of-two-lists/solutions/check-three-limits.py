from math import gcd


def minimize_set(divisor1: int, divisor2: int, unique_cnt1: int, unique_cnt2: int) -> int:
    lcm = divisor1 // gcd(divisor1, divisor2) * divisor2
    needed = unique_cnt1 + unique_cnt2
    lo, hi = 1, 2 * needed
    while lo < hi:
        mid = (lo + hi) // 2
        first = mid - mid // divisor1  # numbers up to mid that list 1 can hold
        second = mid - mid // divisor2  # numbers up to mid that list 2 can hold
        together = mid - mid // lcm  # numbers up to mid that at least one list can hold
        if first >= unique_cnt1 and second >= unique_cnt2 and together >= needed:
            hi = mid
        else:
            lo = mid + 1
    return lo
