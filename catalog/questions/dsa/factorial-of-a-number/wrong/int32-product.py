def factorial(n):
    # Wrong on purpose: the product is kept as a signed 32-bit integer, so its top bits are cut off from 13 on.
    product = 1
    for i in range(2, n + 1):
        full = product * i
        bits = full.bit_length()
        product = full & 0xFFFFFFFF
        if product >= 2 ** 31:
            product -= 2 ** 32
    return product
