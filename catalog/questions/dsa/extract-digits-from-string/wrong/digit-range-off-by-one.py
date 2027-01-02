def extract_digits(s: str) -> str:
    # Wrong on purpose: the upper bound is exclusive, so the digit 9 is dropped.
    out = []
    for ch in s:
        if '0' <= ch < '9':
            out.append(ch)
    return ''.join(out)
