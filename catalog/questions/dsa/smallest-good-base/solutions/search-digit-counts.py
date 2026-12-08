def digit_sum(base: int, digits: int, limit: int) -> int:
    # The sum 1 + base + base^2 + ... with `digits` terms. It stops at limit + 1 once it passes limit.
    total, power = 0, 1
    for i in range(digits):
        total += power
        if total > limit:
            return limit + 1
        if i + 1 < digits:
            if power > limit // base:
                return limit + 1
            power *= base
    return total


def smallest_good_base(n: str) -> str:
    limit = int(n)
    # More ones means a smaller base, so try the largest count first.
    for digits in range(62, 1, -1):
        lo, hi = 2, limit - 1
        while lo <= hi:
            mid = (lo + hi) // 2
            total = digit_sum(mid, digits, limit)
            if total == limit:
                return str(mid)
            if total < limit:
                lo = mid + 1
            else:
                hi = mid - 1
    return str(limit - 1)
