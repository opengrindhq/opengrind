def sum_of_three(num):
    for start in range(-1, num):
        total = start + (start + 1) + (start + 2)
        if total == num:
            return [start, start + 1, start + 2]
        if total > num:
            return []
    return []
