def smallest_number_with_digit_sum(n: int, k: int) -> str:
    if k < 1 or k > 9 * n:
        return "-1"
    digits = [0] * n
    most = 9 * (n - 1)  # the most the digits after the first can add
    first = max(1, k - most)
    digits[0] = first
    rem = k - first
    for i in range(n - 1, 0, -1):
        d = min(9, rem)
        digits[i] = d
        rem -= d
    return "".join(map(str, digits))
