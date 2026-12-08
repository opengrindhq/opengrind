def shift_string(s: str, shifts: list[list[int]]) -> str:
    n = len(s)
    net = sum(amount if direction == 1 else -amount for direction, amount in shifts)
    k = net % n
    return s[n - k:] + s[:n - k]
