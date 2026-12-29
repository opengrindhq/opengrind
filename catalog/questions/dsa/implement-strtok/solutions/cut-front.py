def tokenize(text: str, delimiters: str) -> list[str]:
    tokens = []
    rest = text
    while rest:
        end = 0
        while end < len(rest) and rest[end] not in delimiters:
            end += 1
        if end > 0:
            token = rest[:end]
            tokens.append(token)
        rest = rest[end + 1:]
    return tokens
