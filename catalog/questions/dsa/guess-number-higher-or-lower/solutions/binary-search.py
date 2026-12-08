def guess_number(n):
    lo, hi = 1, n
    while True:
        mid = lo + (hi - lo) // 2
        r = guess(mid)
        if r == 0:
            return mid
        # A reply of -1 means the guess is higher than the secret; 1 means it is lower.
        if r < 0:
            hi = mid - 1
        else:
            lo = mid + 1
