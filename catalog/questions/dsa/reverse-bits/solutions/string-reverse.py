def reverse_bits(n: int) -> int:
    bits = format(n, "032b")  # n as 32 binary digits, leading zeros kept, highest bit first
    flipped = bits[::-1]  # the same digits in the opposite order
    result = int(flipped, 2)
    return result
