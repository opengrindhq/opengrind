def guess_number(n):
    # Wrong on purpose: the upper bound is one short, so the top number n is never guessed.
    lo, hi = 1, n - 1
    while lo <= hi:
        mid = lo + (hi - lo) // 2
        r = guess(mid)
        if r == 0:
            return mid
        if r < 0:
            hi = mid - 1
        else:
            lo = mid + 1
    return -1
