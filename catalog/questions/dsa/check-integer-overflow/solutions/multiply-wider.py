def multiply_overflows(a: int, b: int) -> bool:
    low, top = -2147483648, 2147483647
    product = a * b  # Python integers grow, so this is always exact.
    return product < low or product > top
