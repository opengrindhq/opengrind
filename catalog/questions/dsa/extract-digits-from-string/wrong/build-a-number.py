def extract_digits(s: str) -> str:
    # Wrong on purpose: a number can't hold leading zeros, so they are lost.
    number = 0
    for ch in s:
        if '0' <= ch <= '9':
            number = number * 10 + int(ch)
    return str(number)
