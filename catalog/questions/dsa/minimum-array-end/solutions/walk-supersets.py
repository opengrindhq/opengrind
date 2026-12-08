def min_end(n, x):
    value = x
    for _ in range(n - 1):
        value += 1
        while (value & x) != x:
            value += 1
    return value
