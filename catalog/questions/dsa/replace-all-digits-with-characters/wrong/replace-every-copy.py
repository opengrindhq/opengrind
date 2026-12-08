def replace_digits(s: str) -> str:
    # Wrong on purpose: every copy of the digit is replaced, not only the one being processed.
    for i in range(1, len(s), 2):
        if s[i].isdigit():
            shifted = chr(ord(s[i - 1]) + int(s[i]))
            s = s.replace(s[i], shifted)
    return s
