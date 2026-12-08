def shift_string(s: str, shifts: list[list[int]]) -> str:
    # Wrong on purpose: the remainder keeps the sign of the total, as in C.
    n = len(s)
    net = sum(amount if direction == 1 else -amount for direction, amount in shifts)
    k = net - n * int(net / n)
    return s[n - k:] + s[:n - k]
