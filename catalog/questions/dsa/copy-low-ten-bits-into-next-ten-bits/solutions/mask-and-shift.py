def copy_bits(n: int) -> int:
    low = n & 0x3FF  # bits 0 to 9
    answer = n & ~(0x3FF << 10)  # n with bits 10 to 19 cleared
    answer |= low << 10
    return answer
