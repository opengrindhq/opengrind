def freq_alphabets(s: str) -> str:
    # Wrong on purpose: reads from the right, but after a code it moves only one place left, not three.
    out = []
    i = len(s) - 1
    while i >= 0:
        if s[i] == "#":
            number = int(s[i - 2:i])
            letter = chr(ord("a") + number - 1)
            out.append(letter)
            i -= 1
        else:
            number = int(s[i])
            letter = chr(ord("a") + number - 1)
            out.append(letter)
            i -= 1
    return "".join(reversed(out))
