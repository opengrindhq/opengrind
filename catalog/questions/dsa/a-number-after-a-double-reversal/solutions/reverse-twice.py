def is_same_after_reversals(num):
    first = int(str(num)[::-1])
    second = int(str(first)[::-1])
    return second == num
