def nth_ugly_number(n: int) -> int:
    # Wrong on purpose: when two products tie, only the first pointer moves, so the tie is listed twice.
    ugly = [1]
    i2 = i3 = i5 = 0
    while len(ugly) < n:
        by2 = 2 * ugly[i2]
        by3 = 3 * ugly[i3]
        by5 = 5 * ugly[i5]
        nxt = min(by2, by3, by5)
        ugly.append(nxt)
        if nxt == by2:
            i2 += 1
        elif nxt == by3:
            i3 += 1
        else:
            i5 += 1
    return ugly[-1]
