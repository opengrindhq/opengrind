def compress(chars: list[str]) -> list[str]:
    # Wrong on purpose: writes every count as one character, which only gives a digit below ten.
    out = []
    i = 0
    while i < len(chars):
        j = i
        while j < len(chars) and chars[j] == chars[i]:
            j += 1
        out.append(chars[i])
        if j - i > 1:
            out.append(chr(ord("0") + j - i))
        i = j
    return out
