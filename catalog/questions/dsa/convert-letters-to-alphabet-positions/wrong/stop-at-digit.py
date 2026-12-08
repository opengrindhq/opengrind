def convert_letters(s: str) -> str:
    # Wrong on purpose: treats the first digit as the end of the string.
    parts = []
    for ch in s:
        if ch.isdigit():
            break
        parts.append(str(ord(ch.upper()) - ord('A') + 1))
    return ''.join(parts)
