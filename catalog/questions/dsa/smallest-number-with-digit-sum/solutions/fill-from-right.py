def smallest_number_with_digit_sum(n: int, k: int) -> str:
    if k < 1 or k > 9 * n:
        return "-1"
    digits = [0] * n
    digits[0] = max(1, k - 9 * (n - 1))
    rem = k - digits[0]
    for i in range(n - 1, 0, -1):
        d = min(9, rem)
        digits[i] = d
        rem -= d
    return "".join(map(str, digits))
