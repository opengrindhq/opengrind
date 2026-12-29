def shift_string(s: str, shifts: list[list[int]]) -> str:
    n = len(s)
    for direction, amount in shifts:
        k = amount % n  # full turns change nothing
        cut = n - k if direction == 1 else k
        s = s[cut:] + s[:cut]
    return s
