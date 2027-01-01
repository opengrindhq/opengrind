def sort_letters(s: str) -> str:
    upper, lower = [], []
    for c in s:
        if "A" <= c <= "Z":
            upper.append(c)
        elif "a" <= c <= "z":
            lower.append(c)
    letters = sorted(upper) + sorted(lower)

    chars = list(s)
    k = 0  # the next letter to write
    for i in range(len(chars)):
        if is_letter(chars[i]):
            chars[i] = letters[k]
            k += 1
    return "".join(chars)


def is_letter(c: str) -> bool:
    return "A" <= c <= "Z" or "a" <= c <= "z"
