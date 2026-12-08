def minimum_boxes(n: int) -> int:
    # The largest full corner pyramid that fits: k layers hold k(k+1)(k+2)/6 boxes, k(k+1)/2 of them on the floor.
    k = 0
    while (k + 1) * (k + 2) * (k + 3) // 6 <= n:
        k += 1
    floor = k * (k + 1) // 2
    left = n - k * (k + 1) * (k + 2) // 6

    # The j-th extra floor box costs j boxes in all, so j extra floor boxes cost j(j+1)/2.
    extra = 0
    while (extra + 1) * (extra + 2) // 2 <= left:
        extra += 1
    left -= extra * (extra + 1) // 2
    floor += extra

    if left > 0:
        floor += 1
    return floor
