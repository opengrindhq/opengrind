from bisect import bisect_right


def min_capping_operations(values: list[int], limit: int) -> int:
    a = sorted(values)
    n = len(a)
    if a[0] == a[-1]:
        return 0
    prefix = [0]
    for v in a:
        prefix.append(prefix[-1] + v)

    def total_after_cap(x: int) -> int:
        k = bisect_right(a, x)
        return prefix[k] + x * (n - k)

    low, cap, ops = a[0], a[-1], 0
    while cap > low:
        top = total_after_cap(cap)
        lo, hi = 1, cap - 1
        while lo < hi:
            mid = (lo + hi) // 2
            if total_after_cap(mid) >= top - limit:
                hi = mid
            else:
                lo = mid + 1
        cap = lo
        ops += 1
    return ops
