def extract_digits(s: str) -> str:
    # Wrong on purpose: the upper bound is exclusive, so the digit 9 is dropped.
    return ''.join(ch for ch in s if '0' <= ch < '9')
