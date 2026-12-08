def check(args, expected, actual):
    # Many cuts can be right, so the answer is judged by the rules, not by matching one expected pair.
    arr = args["arr"]
    if expected == [-1, -1]:
        return list(actual) == [-1, -1]
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    i, j = actual
    n = len(arr)
    if not (0 <= i and i + 1 < j and j < n):
        return False

    def value(lo, hi):
        return int("".join(str(bit) for bit in arr[lo:hi]), 2)

    return value(0, i + 1) == value(i + 1, j) == value(j, n)
