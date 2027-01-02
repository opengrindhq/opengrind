def kth_digit(n: int, m: int, k: int) -> int:
    # Wrong on purpose: counts k places from the left, not from the right.
    power = 1
    for _ in range(m):
        power *= n
    text = str(power)
    digit = int(text[k - 1])
    return digit
