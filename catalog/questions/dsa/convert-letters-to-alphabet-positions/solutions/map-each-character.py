def convert_letters(s: str) -> str:
    base = ord('A')
    parts = []
    for ch in s:
        if ch.isdigit():
            piece = ch
        else:
            # The codes of A to Z follow each other, so the gap from A is the number of letters after A.
            letter = ch.upper()
            code = ord(letter)
            gap = code - base
            position = gap + 1
            piece = str(position)
        parts.append(piece)
    return ''.join(parts)
