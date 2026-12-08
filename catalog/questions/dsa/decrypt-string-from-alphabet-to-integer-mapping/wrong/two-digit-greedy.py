def freq_alphabets(s: str) -> str:
    # Wrong on purpose: reads any digit pair from 10 to 26 as one letter, and ignores the hash.
    out = []
    i = 0
    while i < len(s):
        if s[i] == "#":
            i += 1
        elif i + 1 < len(s) and 10 <= int(s[i:i + 2]) <= 26:
            out.append(chr(ord("a") + int(s[i:i + 2]) - 1))
            i += 2
        else:
            out.append(chr(ord("a") + int(s[i]) - 1))
            i += 1
    return "".join(out)
