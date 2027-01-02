def count_command_units(s: str) -> int:
    # Wrong on purpose: a counted pair uses up both digits, so the next pair can never start at its second digit.
    total = len(s)
    i = 0
    while i < len(s) - 1:
        pair = int(s[i:i + 2])
        if pair <= 26:
            total += 1
            i += 2
        else:
            i += 1
    return total
