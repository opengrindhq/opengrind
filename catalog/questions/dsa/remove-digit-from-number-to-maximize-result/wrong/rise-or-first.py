def remove_digit(number: str, digit: str) -> str:
    # Wrong on purpose: when no chosen digit has a bigger digit after it, falls back to the first one.
    first = number.index(digit)
    for i, ch in enumerate(number):
        if ch == digit and i + 1 < len(number) and number[i + 1] > digit:
            return number[:i] + number[i + 1:]
    return number[:first] + number[first + 1:]
