def freq_alphabets(s: str) -> str:
    # Wrong on purpose: reading from the right, a code is taken but the index only steps back one place.
    out = []
    i = len(s) - 1
    while i >= 0:
        if s[i] == "#":
            out.append(chr(ord("a") + int(s[i - 2:i]) - 1))
            i -= 1
        else:
            out.append(chr(ord("a") + int(s[i]) - 1))
            i -= 1
    return "".join(reversed(out))
