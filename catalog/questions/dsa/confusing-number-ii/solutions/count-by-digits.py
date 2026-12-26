def count_confusing_numbers(n: int) -> int:
    rotate = {0: 0, 1: 1, 6: 9, 8: 8, 9: 6}
    digits = str(n)
    length = len(digits)

    # Every number from 1 to n whose digits are all turnable.
    # Shorter numbers: the first digit is 1, 6, 8 or 9, and each later digit is any of the five.
    shorter = 0
    for size in range(1, length):
        shorter += 4 * 5 ** (size - 1)
    turnable = shorter
    all_turnable = True
    for i, ch in enumerate(digits):
        d = int(ch)
        smaller = [x for x in rotate if x < d and not (i == 0 and x == 0)]
        free = 5 ** (length - i - 1)
        block = len(smaller) * free
        turnable += block
        if d not in rotate:
            all_turnable = False
            break
    if all_turnable:
        turnable += 1

    # Turnable numbers that turn into themselves are not confusing.
    same = 0
    for size in range(1, length + 1):
        for text in mirrored(size, rotate):
            in_range = text[0] != "0" and int(text) <= n
            if in_range:
                same += 1
    return turnable - same


def mirrored(size, rotate):
    # Every text of this many digits that turns into itself. The first digit fixes the last one.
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
