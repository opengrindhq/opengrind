def range_bitwise_and(left: int, right: int) -> int:
    # Wrong on purpose: shifts the ends together until equal, then forgets to shift the answer back.
    while left != right:
        left >>= 1
        right >>= 1
    return left
