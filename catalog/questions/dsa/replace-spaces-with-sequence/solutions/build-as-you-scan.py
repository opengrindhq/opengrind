def replace_spaces(text: str) -> str:
    out = []
    for ch in text:
        out.append('@40' if ch == ' ' else ch)
    return ''.join(out)
