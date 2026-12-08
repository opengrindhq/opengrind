def alternating_case(s: str) -> str:
    # Wrong on purpose: the case follows each character's index, so non-letters move the count too.
    out = []
    for i, ch in enumerate(s):
        if ch.isalpha():
            out.append(ch.lower() if i % 2 == 0 else ch.upper())
        else:
            out.append(ch)
    return ''.join(out)
