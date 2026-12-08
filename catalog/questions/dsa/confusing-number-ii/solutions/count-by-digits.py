def count_confusing_numbers(n: int) -> int:
    rotate = {0: 0, 1: 1, 6: 9, 8: 8, 9: 6}
    digits = str(n)
    length = len(digits)

    # Every number from 1 to n whose digits are all turnable.
    turnable = 0
    for size in range(1, length):
        # Shorter numbers: the first digit is 1, 6, 8 or 9, and each later digit is any of the five.
        turnable += 4 * 5 ** (size - 1)
    all_turnable = True
    for i, ch in enumerate(digits):
        d = int(ch)
        smaller = [x for x in rotate if x < d and not (i == 0 and x == 0)]
        turnable += len(smaller) * 5 ** (length - i - 1)
        if d not in rotate:
            all_turnable = False
            break
    if all_turnable:
        turnable += 1

    # Turnable numbers that read the same upside down are not confusing.
    same = 0
    for size in range(1, length + 1):
        for text in mirrored(size, rotate):
            if text[0] != "0" and int(text) <= n:
                same += 1
    return turnable - same


def mirrored(size, rotate):
    if size == 0:
        return [""]
    if size == 1:
        return ["0", "1", "8"]
    inner = mirrored(size - 2, rotate)
    out = []
    for a in (0, 1, 6, 8, 9):
        for middle in inner:
            out.append(str(a) + middle + str(rotate[a]))
    return out
