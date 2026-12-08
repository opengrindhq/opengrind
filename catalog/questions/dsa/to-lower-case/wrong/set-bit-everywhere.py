def to_lower_case(s: str) -> str:
    # Wrong on purpose: sets the 32 bit on every character, which also changes symbols that are not letters.
    return "".join(chr(ord(ch) | 32) for ch in s)
