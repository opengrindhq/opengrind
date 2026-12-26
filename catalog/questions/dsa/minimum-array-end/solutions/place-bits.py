def min_end(n, x):
    remaining = n - 1
    result = x
    bit = 0
    while remaining:
        if ((x >> bit) & 1) == 0:
            digit = remaining & 1
            if digit:
                result |= 1 << bit
            remaining >>= 1
        bit += 1
    return result
