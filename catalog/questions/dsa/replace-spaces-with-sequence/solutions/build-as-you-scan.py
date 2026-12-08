def replace_spaces(text: str) -> str:
    pieces = []
    for ch in text:
        pieces.append('@40' if ch == ' ' else ch)
    return ''.join(pieces)
