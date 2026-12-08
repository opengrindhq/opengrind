def monotone_increasing_digits(n: int) -> int:
    # Wrong on purpose: keeps the digit before the first drop as it is and fills the rest with 9s.
    s = str(n)
    i = 1
    while i < len(s) and s[i - 1] <= s[i]:
        i += 1
    return int(s[:i] + "9" * (len(s) - i))
