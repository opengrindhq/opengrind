def at_most_n_given_digit_set(digits: list[str], n: int) -> int:
    s = str(n)
    m = len(digits)
    # Every number with fewer digits than n is free to use any digit at every place.
    total = sum(m ** length for length in range(1, len(s)))
    for i, ch in enumerate(s):
        # A smaller digit here leaves every later place free.
        smaller = sum(1 for d in digits if d < ch)
        total += smaller * m ** (len(s) - i - 1)
        if ch not in digits:
            return total
    # Every digit of n is in the list, so n itself can be written.
    return total + 1
