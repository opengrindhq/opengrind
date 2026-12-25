def number_of_powerful_int(start, finish, limit, s):
    suffix = int(s)
    unit = 10 ** len(s)
    width = limit + 1
    if finish < suffix:
        return 0
    bound = (finish - suffix) // unit
    digits = str(bound)
    total = 0
    for i, ch in enumerate(digits):
        d = int(ch)
        smaller = min(width, d)
        free = width ** (len(digits) - i - 1)
        added = smaller * free
        total += added
        if d > limit:
            return total
    total += 1
    return total
