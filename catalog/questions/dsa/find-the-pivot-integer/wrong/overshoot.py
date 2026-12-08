def pivot_integer(n: int) -> int:
    # Wrong on purpose: returns the first x where the left total reaches the right total, without checking equality.
    grand_total = n * (n + 1) // 2
    left = 0
    for x in range(1, n + 1):
        left += x
        if left >= grand_total - left + x:
            return x
    return -1
