def flatten_object(text: str) -> list[str]:
    # Wrong on purpose: cuts the text at every brace, colon and comma, even inside a quoted string.
    tokens = []
    piece = ""
    for c in text:
        if c in "{}:,":
            if piece.strip():
                tokens.append(piece.strip())
            tokens.append(c)
            piece = ""
        else:
            piece += c
    if piece.strip():
        tokens.append(piece.strip())

    out = []
    prefixes = []
    key = None
    for tok in tokens:
        if tok == "{":
            prefixes.append(prefixes[-1] + key + "." if prefixes else "")
            key = None
        elif tok == "}":
            prefixes.pop()
        elif tok in ",:":
            continue
        elif key is None:
            key = tok.strip('"')
        else:
            out.append(prefixes[-1] + key + "=" + tok)
            key = None
    return out
