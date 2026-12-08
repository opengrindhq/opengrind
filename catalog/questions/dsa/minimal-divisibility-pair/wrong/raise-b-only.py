def min_divisible_sum(a: int, b: int) -> int:
    # Wrong on purpose: never change a, only raise b to the next multiple of it.
    return (-b) % a
