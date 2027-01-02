def extract_digits(s: str) -> str:
    text = s
    i = 0
    while i < len(text):
        ch = text[i]
        if '0' <= ch <= '9':
            i += 1
        else:
            text = text[:i] + text[i + 1:]
    return text
