import math


def is_square(value: int) -> bool:
    if value < 0:
        return False
    root = math.isqrt(value)  # the largest whole number whose square fits in value
    square = root * root
    return square == value


def is_fibonacci(n: int) -> bool:
    fives = 5 * n * n
    plus = is_square(fives + 4)
    minus = is_square(fives - 4)
    return plus or minus
