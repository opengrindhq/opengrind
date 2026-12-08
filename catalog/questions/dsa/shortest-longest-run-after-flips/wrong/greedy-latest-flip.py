def min_length(s: str, num_ops: int) -> int:
    # Wrong on purpose: when the current run would pass the limit, flip the character that would make it too long.
    def flips_needed(limit):
        flips = 0
        current = None
        length = 0
        for ch in s:
            if ch == current and length == limit:
                flips += 1
                current = "1" if ch == "0" else "0"
                length = 1
            elif ch == current:
                length += 1
            else:
                current = ch
                length = 1
        return flips

    lo, hi = 1, len(s)
    while lo < hi:
        mid = (lo + hi) // 2
        if flips_needed(mid) <= num_ops:
            hi = mid
        else:
            lo = mid + 1
    return lo
