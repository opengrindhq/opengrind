def bit_operations(n: int, i: int) -> list[int]:
    # Wrong on purpose: the check shifts n instead of isolating bit i.
    mask = 1 << i
    return [n >> i, n | mask, n & ~mask, n ^ mask, bin(n).count('1')]
