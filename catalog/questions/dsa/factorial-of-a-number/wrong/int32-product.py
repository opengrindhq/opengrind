def factorial(n):
    # Wrong on purpose: the running product is kept as a signed 32-bit integer, so it wraps around.
    product = 1
    for i in range(2, n + 1):
        product = (product * i) & 0xFFFFFFFF
        if product >= 2 ** 31:
            product -= 2 ** 32
    return product
