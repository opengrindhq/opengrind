def shift_string(s: str, shifts: list[list[int]]) -> str:
    for direction, amount in shifts:
        n = len(s)
        k = amount % n
        if direction == 1:
            s = s[n - k:] + s[:n - k]
        else:
            s = s[k:] + s[:k]
    return s
