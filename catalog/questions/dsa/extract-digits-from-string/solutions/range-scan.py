def extract_digits(s: str) -> str:
    out = []
    for ch in s:
        if '0' <= ch <= '9':
            out.append(ch)
    return ''.join(out)
