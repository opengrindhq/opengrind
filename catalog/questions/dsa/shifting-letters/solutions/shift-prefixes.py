def shifting_letters(s: str, shifts: list[int]) -> str:
    t = list(s)
    for i, x in enumerate(shifts):
        for j in range(i + 1):
            t[j] = chr((ord(t[j]) - 97 + x) % 26 + 97)
    return "".join(t)
