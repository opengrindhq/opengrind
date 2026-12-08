def count_command_units(s: str) -> int:
    total = len(s)
    for i in range(len(s) - 1):
        if int(s[i:i + 2]) <= 26:
            total += 1
    return total
