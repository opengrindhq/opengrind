def smallest_number_with_digit_sum(n: int) -> int:
    # Wrong on purpose: take the largest digits that fit, then join them in the order taken.
    digits = []
    rest = n
    for d in range(9, 0, -1):
        if d <= rest:
            digits.append(d)
            rest -= d
    if rest != 0 or not digits:
        return -1
    return int("".join(str(d) for d in digits))
