def tokenize(text: str, delimiters: str) -> list[str]:
    # Wrong on purpose: a token is kept only when a delimiter ends it.
    tokens = []
    token = ''
    for char in text:
        if char not in delimiters:
            token += char
        elif token:
            tokens.append(token)
            token = ''
    return tokens
