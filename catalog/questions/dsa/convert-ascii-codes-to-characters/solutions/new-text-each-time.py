def ascii_to_string(codes: list[int]) -> str:
    text = ""
    for i, code in enumerate(codes):
        ch = chr(code)
        text = text + ch
    return text
