def smallest_number_with_digit_sum(n: int, k: int) -> str:
    # Wrong on purpose: fill from the right, but let the first digit be 0.
    if k > 9 * n:
        return "-1"
    digits = [0] * n
    rem = k
    for i in range(n - 1, -1, -1):
        d = min(9, rem)
        digits[i] = d
        rem -= d
    return "".join(map(str, digits))
