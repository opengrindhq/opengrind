def to_lower_case(s: str) -> str:
    # Wrong on purpose: the range stops one code too early, so Z is never changed.
    out = []
    for ch in s:
        code = ord(ch)
        if 65 <= code < 90:
            small = code + 32
            out.append(chr(small))
        else:
            out.append(ch)
    return "".join(out)
