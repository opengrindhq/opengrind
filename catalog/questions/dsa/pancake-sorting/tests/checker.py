def check(args, expected, actual):
    arr = args["arr"]
    n = len(arr)
    if not isinstance(actual, list) or len(actual) > 10 * n:
        return False
    cur = list(arr)
    for k in actual:
        if not isinstance(k, int) or isinstance(k, bool) or not 1 <= k <= n:
            return False
        cur[:k] = cur[:k][::-1]
    return cur == sorted(arr)
