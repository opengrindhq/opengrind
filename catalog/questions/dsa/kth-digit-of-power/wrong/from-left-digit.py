def kth_digit(n: int, m: int, k: int) -> int:
    # Wrong on purpose: reads position k counting from the left instead of the right.
    return int(str(n ** m)[k - 1])
