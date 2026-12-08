def multiply_overflows(a: int, b: int) -> bool:
    # Wrong on purpose: only the upper limit is checked.
    return a * b > 2147483647
