def remove_digit(number: str, digit: str) -> str:
    # Wrong on purpose: always removes the first occurrence.
    i = number.index(digit)
    return number[:i] + number[i + 1:]
