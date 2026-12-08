def check(args, expected, actual):
    arr = args['arr']
    if expected == [-1, -1]:
        return actual == [-1, -1]
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    s, e = actual
    if not (isinstance(s, int) and isinstance(e, int)):
        return False
    if not (1 <= s <= e <= len(arr)):
        return False
    seg = arr[s - 1:e]
    return max(seg) - min(seg) > len(seg)
