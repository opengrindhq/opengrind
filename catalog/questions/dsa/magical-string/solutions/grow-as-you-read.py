def magical_string(n: int) -> int:
    digits = [1, 2, 2]
    reader, next_digit = 2, 1
    while len(digits) < n:
        digits.extend([next_digit] * digits[reader])
        next_digit = 3 - next_digit
        reader += 1
    return digits[:n].count(1)
