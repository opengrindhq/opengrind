def at_most_n_given_digit_set(digits: list[str], n: int) -> int:
    s = str(n)
    m = len(digits)
    # Every number with fewer digits than n is free to use any digit at every place.
    shorter = 0
    for length in range(1, len(s)):
        shorter += m ** length
    total = shorter
    for i, ch in enumerate(s):
        # Every place before this one matches n. A smaller digit here leaves every later place free.
        smaller = sum(1 for d in digits if d < ch)
        free = m ** (len(s) - i - 1)
        added = smaller * free
        total += added
        if ch not in digits:
            return total
    # Every digit of n is in the list, so n itself can be written.
    total += 1
    return total
