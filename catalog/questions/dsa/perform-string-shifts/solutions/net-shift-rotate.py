def shift_string(s: str, shifts: list[list[int]]) -> str:
    n = len(s)
    net = 0  # right moves add, left moves take away
    for direction, amount in shifts:
        if direction == 1:
            net += amount
        else:
            net -= amount
    k = net % n  # 0 to n - 1 in Python, even when net is negative
    cut = n - k
    rotated = s[cut:] + s[:cut]
    return rotated
