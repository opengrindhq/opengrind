def min_operations(a, b):
    # Wrong on purpose: always copy the largest element of a.
    a = sorted(a)
    a.append(a[-1])
    b = sorted(b)
    return 1 + sum(abs(x - y) for x, y in zip(a, b))
