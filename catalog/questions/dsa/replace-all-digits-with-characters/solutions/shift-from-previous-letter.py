def replace_digits(s: str) -> str:
    chars = list(s)
    for i in range(1, len(chars), 2):
        # Letters are never replaced, so the letter before a digit is always the original one.
        chars[i] = chr(ord(chars[i - 1]) + int(chars[i]))
    return "".join(chars)
