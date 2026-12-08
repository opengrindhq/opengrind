def max_profit(a, b, k):
    n = len(a)
    best = 0
    for mask in range(1 << n):
        or_value = 0
        total = 0
        for i in range(n):
            if mask >> i & 1:
                or_value |= a[i]
                total += b[i]
        if or_value <= k and total > best:
            best = total
    return best
