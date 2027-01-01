def count_command_units(s: str) -> int:
    total = len(s)
    for i in range(len(s) - 1):
        pair = int(s[i:i + 2])
        if pair <= 26:
            total += 1
    return total
