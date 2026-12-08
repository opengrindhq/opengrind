def reverse_bytes(x: int) -> int:
    # Wrong on purpose: only the lowest four bytes are reversed.
    result = 0
    for _ in range(4):
        result = (result << 8) | (x & 0xFF)
        x >>= 8
    return result
