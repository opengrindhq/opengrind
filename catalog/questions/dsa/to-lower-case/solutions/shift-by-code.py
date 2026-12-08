def to_lower_case(s: str) -> str:
    out = []
    for ch in s:
        code = ord(ch)
        if 65 <= code <= 90:
            # 'a' is 32 above 'A' in character codes, and every capital letter has the same gap.
            out.append(chr(code + 32))
        else:
            out.append(ch)
    return "".join(out)
