def minimum_sum(n, k):
    # Values from 1 to k // 2 never clash with each other, so take as many of them as the set needs.
    small = min(n, k // 2)
    rest = n - small
    # The rest are k, k + 1, and so on. Any pair that includes one of them sums to more than k.
    return small * (small + 1) // 2 + rest * k + rest * (rest - 1) // 2
