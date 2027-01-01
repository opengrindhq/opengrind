def convert_letters(s: str) -> str:
    alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
    parts = []
    for ch in s:
        if ch.isdigit():
            piece = ch
        else:
            letter = ch.upper()
            position = 0
            for other in alphabet:
                position += 1
                if other == letter:
                    break
            piece = str(position)
        parts.append(piece)
    return ''.join(parts)
