def bit_operations(n: int, i: int) -> list[int]:
    # Wrong on purpose: XOR clears bit i only when it was 1. When it was 0, XOR sets it.
    mask = 1 << i
    return [(n >> i) & 1, n | mask, n ^ mask, n ^ mask, bin(n).count('1')]
