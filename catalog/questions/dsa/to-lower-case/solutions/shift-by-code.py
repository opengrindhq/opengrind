def to_lower_case(s: str) -> str:
    out = []
    for ch in s:
        code = ord(ch)
        # 65 is the code of 'A' and 90 the code of 'Z'. Both ends count.
        if 65 <= code <= 90:
            # Every small letter's code is 32 more than its capital's.
            small = code + 32
            out.append(chr(small))
        else:
            out.append(ch)
    return "".join(out)
