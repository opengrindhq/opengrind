def convert_letters(s: str) -> str:
    parts = []
    for ch in s:
        if ch.isdigit():
            parts.append(ch)
        else:
            parts.append(str(ord(ch.upper()) - ord('A') + 1))
    return ''.join(parts)
