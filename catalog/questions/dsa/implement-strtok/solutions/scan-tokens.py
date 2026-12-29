def tokenize(text: str, delimiters: str) -> list[str]:
    tokens = []
    i, n = 0, len(text)
    while i < n:
        if text[i] in delimiters:
            i += 1
            continue
        j = i
        while j < n and text[j] not in delimiters:
            j += 1
        token = text[i:j]
        tokens.append(token)
        i = j
    return tokens
