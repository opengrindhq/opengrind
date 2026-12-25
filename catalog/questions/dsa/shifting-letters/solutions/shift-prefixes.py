def shifting_letters(s: str, shifts: list[int]) -> str:
    out = list(s)
    for i in range(len(s)):
        shift = shifts[i]
        # The shift at index i moves every letter from 0 through i.
        for j in range(i + 1):
            out[j] = chr((ord(out[j]) - 97 + shift) % 26 + 97)
    return "".join(out)
