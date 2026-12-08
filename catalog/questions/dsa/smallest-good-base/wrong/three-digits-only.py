def smallest_good_base(n: str) -> str:
    # Wrong on purpose: only rows of exactly three ones are searched; anything else falls back to two ones.
    total = int(n)
    lo, hi = 2, total - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        s = 1 + mid + mid * mid
        if s == total:
            return str(mid)
        if s < total:
            lo = mid + 1
        else:
            hi = mid - 1
    return str(total - 1)
