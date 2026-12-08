def minimum_boxes(n: int) -> int:
    k = 0
    while (k + 1) * (k + 2) * (k + 3) // 6 <= n:
        k += 1
    floor = k * (k + 1) // 2
    left = n - k * (k + 1) * (k + 2) // 6

    extra = 0
    while (extra + 1) * (extra + 2) // 2 <= left:
        extra += 1
    return floor + extra
