def min_flips(s: str) -> int:
    n = len(s)
    # The pattern has 0 at even positions of the doubled string. count is how many characters
    # in the window differ from it; the opposite pattern differs at all the others.
    count = 0
    best = n
    for k in range(2 * n):
        start = max(0, k - n + 1)
        entering = s[k % n]
        wanted = str(k % 2)
        if entering != wanted:
            count += 1
        if k >= n:
            leaving = s[start - 1]
            leaving_wanted = str((start - 1) % 2)
            if leaving != leaving_wanted:
                count -= 1
        if k >= n - 1:
            other = n - count
            best = min(best, count, other)
    return best
