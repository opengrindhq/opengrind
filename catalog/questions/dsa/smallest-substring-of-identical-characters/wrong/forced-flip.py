def min_length(s: str, num_ops: int) -> int:
    # Wrong on purpose: flip a character only when its run would pass the limit.
    def flips_needed(limit: int) -> int:
        flips = 0
        run = 0
        prev = -1
        for bit in s:
            value = int(bit)
            run = run + 1 if value == prev else 1
            if run > limit:
                value ^= 1
                flips += 1
                run = 1
            prev = value
        return flips

    lo, hi = 1, len(s)
    while lo < hi:
        mid = (lo + hi) // 2
        if flips_needed(mid) <= num_ops:
            hi = mid
        else:
            lo = mid + 1
    return lo
