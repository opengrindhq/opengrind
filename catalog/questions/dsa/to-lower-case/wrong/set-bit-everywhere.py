def to_lower_case(s: str) -> str:
    # Wrong on purpose: turns on 32 in every code, which also changes characters that are not letters.
    out = []
    for ch in s:
        code = ord(ch)
        small = code | 32
        out.append(chr(small))
    return "".join(out)
