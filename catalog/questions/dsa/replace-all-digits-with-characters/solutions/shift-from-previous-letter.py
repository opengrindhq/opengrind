def replace_digits(s: str) -> str:
    chars = list(s)
    for i in range(1, len(chars), 2):
        # Letters are never written over, so the letter before a digit is always the one from s.
        letter = chars[i - 1]
        shift = int(chars[i])
        moved = chr(ord(letter) + shift)
        chars[i] = moved
    return "".join(chars)
