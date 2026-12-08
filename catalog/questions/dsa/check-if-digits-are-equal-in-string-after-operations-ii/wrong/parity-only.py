def has_same_digits(s):
    # Wrong on purpose: compares only the parity of the two final digits, so it misses the mod 5 part.
    m = len(s) - 2
    first = second = 0
    for i in range(m + 1):
        if (i & m) == i:
            first += int(s[i])
            second += int(s[i + 1])
    return first % 2 == second % 2
