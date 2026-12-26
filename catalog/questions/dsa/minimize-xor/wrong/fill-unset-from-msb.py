def minimize_xor(num1: int, num2: int) -> int:
    target = bin(num2).count("1")
    x = 0

    for i in range(31, -1, -1):
        if target > 0 and (num1 & (1 << i)):
            x |= 1 << i
            target -= 1

    # Mistake: extra set bits go in the highest positions below num1's top set bit where x has a 0
    for i in range(num1.bit_length() - 1, -1, -1):
        if target > 0 and not (x & (1 << i)):
            x |= 1 << i
            target -= 1

    # Only when those are full, go on to the lowest positions above it
    for i in range(num1.bit_length(), 32):
        if target > 0 and not (x & (1 << i)):
            x |= 1 << i
            target -= 1

    return x
