def number_of_powerful_int(start, finish, limit, s):
    suffix = int(s)
    unit = 10 ** len(s)
    width = limit + 1
    if finish < suffix:
        return 0
    digits = str((finish - suffix) // unit)
    total = 0
    for i, ch in enumerate(digits):
        d = int(ch)
        total += min(width, d) * width ** (len(digits) - i - 1)
        if d > limit:
            return total
    return total + 1
