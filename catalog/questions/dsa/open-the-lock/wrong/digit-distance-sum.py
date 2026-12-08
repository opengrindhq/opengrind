def open_lock(deadends: list[str], target: str) -> int:
    # Wrong on purpose: adds up the shortest turn for each dial and ignores the dead ends on the way.
    if "0000" in deadends:
        return -1
    total = 0
    for start_digit, want in zip("0000", target):
        up = (int(want) - int(start_digit)) % 10
        total += min(up, 10 - up)
    return total
