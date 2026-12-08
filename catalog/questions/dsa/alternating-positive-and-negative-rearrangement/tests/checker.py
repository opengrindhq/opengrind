def check(args, expected, actual):
    arr = args['arr']
    if sorted(actual) != sorted(arr):
        return False
    p = sum(1 for x in arr if x >= 0)
    q = len(arr) - p
    m = min(p, q)
    for i in range(2 * m - 1):
        if (actual[i] >= 0) == (actual[i + 1] >= 0):
            return False
    tail_non_negative = p > q
    for x in actual[2 * m:]:
        if (x >= 0) != tail_non_negative:
            return False
    return True
