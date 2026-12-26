def remove_digit(number: str, digit: str) -> str:
    # Wrong on purpose: always removes the first copy.
    i = number.index(digit)
    return number[:i] + number[i + 1:]
