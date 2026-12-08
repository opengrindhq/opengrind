def nth_ugly_number(n: int) -> int:
    # Wrong on purpose: only the factors 2 and 3 are used, so multiples of 5 never appear.
    ugly = [1]
    i2 = i3 = 0
    while len(ugly) < n:
        by2 = 2 * ugly[i2]
        by3 = 3 * ugly[i3]
        nxt = min(by2, by3)
        ugly.append(nxt)
        if nxt == by2:
            i2 += 1
        if nxt == by3:
            i3 += 1
    return ugly[-1]
