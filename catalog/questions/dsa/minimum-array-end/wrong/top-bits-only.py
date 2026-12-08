def min_end(n, x):
    # Wrong on purpose: only the bits above the top bit of x are used, so zero bits inside x are wasted.
    return x | ((n - 1) << x.bit_length())
