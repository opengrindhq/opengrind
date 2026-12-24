def guess_number(n):
    lo, hi = 1, n
    while True:
        mid = lo + (hi - lo) // 2
        reply = guess(mid)
        if reply == 0:
            return mid
        # A reply of -1 means the guess is higher than the secret; 1 means it is lower.
        if reply < 0:
            hi = mid - 1
        else:
            lo = mid + 1
