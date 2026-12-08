def bit_operations(n: int, i: int) -> list[int]:
    mask = 1 << i
    return [int((n & mask) != 0), n | mask, n & ~mask, n ^ mask, bin(n).count('1')]
