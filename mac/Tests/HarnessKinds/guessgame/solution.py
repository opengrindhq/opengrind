def guess_number(n):
    lo, hi = 1, n
    while True:
        mid = (lo + hi) // 2
        r = guess(mid)
        if r == 0:
            return mid
        if r < 0:
            hi = mid - 1
        else:
            lo = mid + 1
