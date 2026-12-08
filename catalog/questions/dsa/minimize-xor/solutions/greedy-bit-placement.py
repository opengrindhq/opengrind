def minimize_xor(num1: int, num2: int) -> int:
    target = bin(num2).count("1")
    x = 0

    # Pass 1: cancel highest set bits of num1
    for i in range(31, -1, -1):
        if target > 0 and (num1 & (1 << i)):
            x |= 1 << i
            target -= 1

    # Pass 2: fill remaining quota at lowest available positions
    for i in range(32):
        if target > 0 and not (x & (1 << i)):
            x |= 1 << i
            target -= 1

    return x
