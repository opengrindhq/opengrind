def sum_of_three(num):
    start = -1
    while 3 * start + 3 < num:
        start += 1
    if 3 * start + 3 == num:
        return [start, start + 1, start + 2]
    return []
