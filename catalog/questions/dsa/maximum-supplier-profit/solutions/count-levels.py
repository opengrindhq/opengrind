def max_profit(arr: list[int], m: int) -> int:
    def count_at_least(t: int) -> int:
        return sum(a - t + 1 for a in arr if a >= t)
    lo, hi = 1, max(arr)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if count_at_least(mid) >= m:
            lo = mid
        else:
            hi = mid - 1
    t = lo
    # Every pick above level t is taken; the remaining picks each earn exactly t.
    total, taken = 0, 0
    for a in arr:
        if a > t:
            s, d = t + 1 + a, a - t
            total += (s // 2) * d if s % 2 == 0 else s * (d // 2)
            taken += d
    return total + (m - taken) * t
