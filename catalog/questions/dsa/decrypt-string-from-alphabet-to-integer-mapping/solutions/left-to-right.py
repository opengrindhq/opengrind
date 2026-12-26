def freq_alphabets(s: str) -> str:
    out = []
    i = 0
    while i < len(s):
        # The character two places ahead, or nothing past the end of the string.
        ahead = s[i + 2] if i + 2 < len(s) else ""
        if ahead == "#":
            number = int(s[i:i + 2])
            letter = chr(ord("a") + number - 1)
            out.append(letter)
            used = 3
        else:
            number = int(s[i])
            letter = chr(ord("a") + number - 1)
            out.append(letter)
            used = 1
        i += used
    return "".join(out)
