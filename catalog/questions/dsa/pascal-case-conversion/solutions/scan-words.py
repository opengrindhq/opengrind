def to_pascal_case(text: str) -> str:
    out = []
    start_of_word = True
    for ch in text:
        if ch == ' ':
            start_of_word = True
        else:
            out.append(ch.upper() if start_of_word else ch)
            start_of_word = False
    return ''.join(out)
