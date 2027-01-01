def alternating_case(s: str) -> str:
    out = []
    count = 0  # letters passed so far
    for i in range(len(s)):
        ch = s[i]
        if ch.isalpha():
            turn = count % 2  # 0: lowercase, 1: uppercase
            out.append(ch.lower() if turn == 0 else ch.upper())
            count += 1
        else:
            out.append(ch)
    return ''.join(out)
