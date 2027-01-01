def count_command_units(s: str) -> int:
    total = 0
    for start in range(len(s)):
        for end in range(start, len(s)):
            width = end - start + 1
            if width == 1:
                total += 1
            elif width == 2:
                pair = int(s[start:end + 1])
                if pair <= 26:
                    total += 1
    return total
