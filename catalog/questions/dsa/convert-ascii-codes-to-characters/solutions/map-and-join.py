def ascii_to_string(codes: list[int]) -> str:
    pieces = []
    for i, code in enumerate(codes):
        ch = chr(code)
        pieces.append(ch)
    return ''.join(pieces)
