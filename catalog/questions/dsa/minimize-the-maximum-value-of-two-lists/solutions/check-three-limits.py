from math import gcd


def minimize_set(divisor1: int, divisor2: int, unique_cnt1: int, unique_cnt2: int) -> int:
    lcm = divisor1 * divisor2 // gcd(divisor1, divisor2)

    def feasible(limit: int) -> bool:
        return (limit - limit // divisor1 >= unique_cnt1
                and limit - limit // divisor2 >= unique_cnt2
                and limit - limit // lcm >= unique_cnt1 + unique_cnt2)

    lo, hi = 1, 2 * (unique_cnt1 + unique_cnt2)
    while lo < hi:
        mid = (lo + hi) // 2
        if feasible(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
