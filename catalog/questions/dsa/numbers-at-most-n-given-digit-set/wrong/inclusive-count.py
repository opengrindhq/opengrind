def at_most_n_given_digit_set(digits: list[str], n: int) -> int:
    # Wrong on purpose: the count at each place includes the digit that matches n's digit.
    s = str(n)
    m = len(digits)
    total = sum(m ** length for length in range(1, len(s)))
    for i, ch in enumerate(s):
        at_or_below = sum(1 for d in digits if d <= ch)
        total += at_or_below * m ** (len(s) - i - 1)
        if ch not in digits:
            return total
    return total + 1
