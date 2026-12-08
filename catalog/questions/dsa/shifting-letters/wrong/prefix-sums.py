def shifting_letters(s: str, shifts: list[int]) -> str:
    # Wrong on purpose: the total comes from the front, so each letter collects the shifts before it.
    out = list(s)
    total = 0
    for i in range(len(s)):
        total = (total + shifts[i]) % 26
        out[i] = chr((ord(s[i]) - 97 + total) % 26 + 97)
    return "".join(out)
