# Wrong on purpose: the formula shifts left instead of right.
def gray_code(n):
    mask = (1 << n) - 1
    return [(i ^ (i << 1)) & mask for i in range(1 << n)]
