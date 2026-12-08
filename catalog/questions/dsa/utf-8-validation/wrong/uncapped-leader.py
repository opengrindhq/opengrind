def valid_utf8(data: list[int]) -> bool:
    # Wrong on purpose: the leading one bits set the length with no cap, so 11111xxx leaders pass too.
    owed = 0
    for b in data:
        if owed == 0:
            if b >> 7 == 0:
                continue
            ones = 0
            while ones < 8 and (b >> (7 - ones)) & 1:
                ones += 1
            if ones == 1:
                return False
            owed = ones - 1
        else:
            if b >> 6 != 0b10:
                return False
            owed -= 1
    return owed == 0
