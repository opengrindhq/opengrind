def copy_bits(n: int) -> int:
    answer = n
    for i in range(9, -1, -1):
        bit = (n >> i) & 1  # bit i of n
        target = i + 10  # the place it is copied to
        if bit == 1:
            answer |= 1 << target
        else:
            answer &= ~(1 << target)
    return answer
