def integer_break(n):
    # best[m] is the largest product when m is cut at least once. A 1 can't be cut, so best[1] stays 0.
    best = [0] * (n + 1)
    for m in range(2, n + 1):
        products = []
        for first in range(1, m):
            rest = m - first
            rest_most = max(rest, best[rest])  # keep the rest whole, or cut it at its best
            products.append(first * rest_most)
        best[m] = max(products)
    return best[n]
