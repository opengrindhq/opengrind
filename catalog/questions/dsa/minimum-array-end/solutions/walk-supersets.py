def min_end(n, x):
    value = x
    for _ in range(n - 1):
        value += 1
        kept = value & x
        while kept != x:
            value += 1
            kept = value & x
    return value
