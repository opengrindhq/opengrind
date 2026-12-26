def minimize_xor(num1: int, num2: int) -> int:
    target = bin(num2).count("1")
    x = num1
    current = bin(x).count("1")

    while current > target:
        # Clear the lowest set bit
        x &= x - 1
        current -= 1

    while current < target:
        # Set the lowest position where x has a 0
        for i in range(32):
            if not (x & (1 << i)):
                x |= 1 << i
                current += 1
                break

    return x
