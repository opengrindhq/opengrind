def shifting_letters(s: str, shifts: list[int]) -> str:
    out = list(s)
    total = 0
    for i in range(len(s) - 1, -1, -1):
        # Letter i is moved by every operation from index i onward.
        total = (total + shifts[i]) % 26
        out[i] = chr((ord(s[i]) - 97 + total) % 26 + 97)
    return "".join(out)
