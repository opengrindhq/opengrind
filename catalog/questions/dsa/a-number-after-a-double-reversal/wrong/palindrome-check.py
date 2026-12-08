def is_same_after_reversals(num):
    s = str(num)
    return s == s[::-1]
