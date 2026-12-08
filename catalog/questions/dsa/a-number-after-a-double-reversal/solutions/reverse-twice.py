def is_same_after_reversals(num):
    first = int(str(num)[::-1])
    return int(str(first)[::-1]) == num
