def largest_of_three(a: int, b: int, c: int) -> int:
    # Wrong on purpose: the third number is never compared.
    return a if a > b else b
