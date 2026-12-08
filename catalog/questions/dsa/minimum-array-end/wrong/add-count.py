def min_end(n, x):
    # Wrong on purpose: adds the count to x, which can drop bits that x has set.
    return x + n - 1
