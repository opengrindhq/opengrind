def monotone_increasing_digits(n: int) -> int:
    # Wrong on purpose: lowers only the digit before the first drop and never steps back over earlier digits.
    digits = list(str(n))
    i = 1
    while i < len(digits) and digits[i - 1] <= digits[i]:
        i += 1
    if i < len(digits):
        digits[i - 1] = str(int(digits[i - 1]) - 1)
        for j in range(i, len(digits)):
            digits[j] = "9"
    return int("".join(digits))
