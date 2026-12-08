def pivot_integer(n: int) -> int:
    # Wrong on purpose: the right-hand total starts after x, so x is counted only on the left.
    for x in range(1, n + 1):
        if sum(range(1, x + 1)) == sum(range(x + 1, n + 1)):
            return x
    return -1
