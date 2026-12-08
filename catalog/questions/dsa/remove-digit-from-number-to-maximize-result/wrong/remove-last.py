def remove_digit(number: str, digit: str) -> str:
    # Wrong on purpose: always removes the last occurrence.
    i = number.rindex(digit)
    return number[:i] + number[i + 1:]
