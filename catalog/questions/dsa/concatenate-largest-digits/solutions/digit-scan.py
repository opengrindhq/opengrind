def top_digit(x: int) -> int:
    best = 0
    while x > 0:
        best = max(best, x % 10)
        x //= 10
    return best


def concatenate_largest_digits(a: int, b: int, c: int) -> int:
    return top_digit(a) * 100 + top_digit(b) * 10 + top_digit(c)
