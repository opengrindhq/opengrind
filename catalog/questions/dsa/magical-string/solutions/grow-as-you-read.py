def magical_string(n: int) -> int:
    digits = [1, 2, 2]
    length, reader, next_digit = 3, 2, 1
    while length < n:
        copies = digits[reader]
        block = [next_digit] * copies
        digits.extend(block)
        length = len(digits)
        next_digit = 3 - next_digit
        reader += 1

    ones = 0
    for k in range(n):
        if digits[k] == 1:
            ones += 1
    return ones
