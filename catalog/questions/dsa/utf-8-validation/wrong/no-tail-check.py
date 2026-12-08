def valid_utf8(data: list[int]) -> bool:
    # Wrong on purpose: every byte's pattern is checked, but a character cut off at the end is not noticed.
    owed = 0
    for b in data:
        if owed == 0:
            if b >> 7 == 0:
                continue
            if b >> 5 == 0b110:
                owed = 1
            elif b >> 4 == 0b1110:
                owed = 2
            elif b >> 3 == 0b11110:
                owed = 3
            else:
                return False
        else:
            if b >> 6 != 0b10:
                return False
            owed -= 1
    return True
