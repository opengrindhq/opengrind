def freq_alphabets(s: str) -> str:
    # Wrong on purpose: reads any two digits from 10 to 26 as one letter, and ignores the hash.
    out = []
    i = 0
    while i < len(s):
        if s[i] == "#":
            i += 1
        elif i + 1 < len(s) and 10 <= int(s[i:i + 2]) <= 26:
            number = int(s[i:i + 2])
            letter = chr(ord("a") + number - 1)
            out.append(letter)
            i += 2
        else:
            number = int(s[i])
            letter = chr(ord("a") + number - 1)
            out.append(letter)
            i += 1
    return "".join(out)
