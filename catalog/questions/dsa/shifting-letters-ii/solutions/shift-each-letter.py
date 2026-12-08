def shifting_letters(s: str, shifts: list[list[int]]) -> str:
    chars = list(s)
    for start, end, direction in shifts:
        step = 1 if direction == 1 else -1
        for i in range(start, end + 1):
            chars[i] = chr((ord(chars[i]) - ord("a") + step) % 26 + ord("a"))
    return "".join(chars)
