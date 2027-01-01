def alternating_case(s: str) -> str:
    out = []
    for i in range(len(s)):
        ch = s[i]
        before = 0  # letters before position i, counted again each time
        for j in range(i):
            if s[j].isalpha():
                before += 1
        if ch.isalpha():
            turn = before % 2  # 0: lowercase, 1: uppercase
            out.append(ch.lower() if turn == 0 else ch.upper())
        else:
            out.append(ch)
    return ''.join(out)
