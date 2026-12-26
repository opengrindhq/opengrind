def min_end(n, x):
    # Wrong on purpose: only the places above the highest one of x are used, so a free place lower down is wasted.
    return x | ((n - 1) << x.bit_length())
