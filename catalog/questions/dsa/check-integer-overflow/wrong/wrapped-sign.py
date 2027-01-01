def multiply_overflows(a: int, b: int) -> bool:
    # Wrong on purpose: multiply in 32 bits, then trust the sign of what is left.
    product = (a * b) & 0xFFFFFFFF
    if product > 2147483647:
        product -= 4294967296
    return product != 0 and (product < 0) != ((a < 0) != (b < 0))
