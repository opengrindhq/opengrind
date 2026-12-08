def max_profit(a, b, k):
    # Wrong on purpose: take the largest B values first, whenever the OR still fits.
    order = sorted(range(len(a)), key=lambda i: -b[i])
    or_value = 0
    total = 0
    for i in order:
        if (or_value | a[i]) <= k:
            or_value |= a[i]
            total += b[i]
    return total
