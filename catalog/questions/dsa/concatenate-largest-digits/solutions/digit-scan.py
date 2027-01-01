def top_digit(x: int) -> int:
    best = 0
    while x > 0:
        digit = x % 10
        best = max(best, digit)
        x //= 10
    return best


def concatenate_largest_digits(a: int, b: int, c: int) -> int:
    first = top_digit(a)
    second = top_digit(b)
    third = top_digit(c)
    return first * 100 + second * 10 + third
