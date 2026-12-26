def pivot_integer(n: int) -> int:
    # Wrong on purpose: the right total starts after x, so x is counted only in the left total.
    for x in range(1, n + 1):
        left = sum(range(1, x + 1))
        right = sum(range(x + 1, n + 1))
        if left == right:
            return x
    return -1
