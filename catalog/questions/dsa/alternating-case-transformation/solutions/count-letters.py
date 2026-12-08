def alternating_case(s: str) -> str:
    out = []
    count = 0
    for ch in s:
        if ch.isalpha():
            out.append(ch.lower() if count % 2 == 0 else ch.upper())
            count += 1
        else:
            out.append(ch)
    return ''.join(out)
