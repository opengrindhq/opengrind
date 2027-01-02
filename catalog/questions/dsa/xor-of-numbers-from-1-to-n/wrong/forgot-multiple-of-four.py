def xor_up_to(n: int) -> int:
    # Wrong on purpose: a multiple of 4 is treated as if it ended a full block, so it returns 0 instead of n.
    r = n % 4
    if r == 1:
        return 1
    if r == 2:
        return n + 1
    return 0
