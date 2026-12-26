def replace_digits(s: str) -> str:
    # Wrong on purpose: every copy of the digit is replaced, not only the one at i.
    for i in range(1, len(s), 2):
        if s[i].isdigit():
            letter = s[i - 1]
            shift = int(s[i])
            moved = chr(ord(letter) + shift)
            s = s.replace(s[i], moved)
    return s
