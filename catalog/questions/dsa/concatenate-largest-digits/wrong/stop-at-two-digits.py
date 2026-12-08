def concatenate_largest_digits(a: int, b: int, c: int) -> int:
    # Wrong on purpose: the loop stops as soon as the number is ten or less, so one-digit numbers score zero.
    def top_digit(x: int) -> int:
        best = 0
        while x > 10:
            best = max(best, x % 10)
            x //= 10
        return best
    return top_digit(a) * 100 + top_digit(b) * 10 + top_digit(c)
