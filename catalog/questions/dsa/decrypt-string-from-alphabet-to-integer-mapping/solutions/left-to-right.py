def freq_alphabets(s: str) -> str:
    out = []
    i = 0
    while i < len(s):
        if i + 2 < len(s) and s[i + 2] == "#":
            out.append(chr(ord("a") + int(s[i:i + 2]) - 1))
            i += 3
        else:
            out.append(chr(ord("a") + int(s[i]) - 1))
            i += 1
    return "".join(out)
