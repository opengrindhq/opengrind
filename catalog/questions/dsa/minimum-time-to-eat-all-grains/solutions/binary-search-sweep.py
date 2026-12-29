def min_time(hens: list[int], grains: list[int]) -> int:
    hens = sorted(hens)
    grains = sorted(grains)
    n = len(grains)

    # The first hen alone can walk to the first grain and then on to the last.
    lo, hi = 0, abs(hens[0] - grains[0]) + grains[-1] - grains[0]
    while lo < hi:
        mid = (lo + hi) // 2
        g = 0  # how many grains, from the left, are eaten in mid seconds
        for h in hens:
            if g == n:
                break
            x = grains[g]  # the leftmost uneaten grain
            near, far = h - mid, h + mid
            if x < near:
                break  # every later hen is even further from it
            if x > far:
                continue  # this hen can't help, but a later one may
            if x >= h:
                reach = far
            else:
                d = h - x
                left_first = mid - 2 * d  # seconds left once it is back home
                right_first = (mid - d) // 2  # each step out is walked back too
                reach = h + max(left_first, right_first)
            while g < n and grains[g] <= reach:
                g += 1
        if g == n:
            hi = mid  # more time works too; mid may still be the least
        else:
            lo = mid + 1  # less time fails too
    return lo
