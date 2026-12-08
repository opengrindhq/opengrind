def to_lower_case(s: str) -> str:
    # Wrong on purpose: the range check stops one code short, so Z is never changed.
    out = []
    for ch in s:
        code = ord(ch)
        if 65 <= code < 90:
            out.append(chr(code + 32))
        else:
            out.append(ch)
    return "".join(out)
