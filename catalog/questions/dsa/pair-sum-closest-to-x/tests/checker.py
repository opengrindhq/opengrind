def check(args, expected, actual):
    arr = args['arr']
    x = args['x']
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    a, b = actual
    if a > b:
        return False
    if not isinstance(a, int) or not isinstance(b, int):
        return False
    if a == b:
        if arr.count(a) < 2:
            return False
    elif a not in arr or b not in arr:
        return False
    best = None
    left, right = 0, len(arr) - 1
    while left < right:
        total = arr[left] + arr[right]
        gap = abs(total - x)
        if best is None or gap < best:
            best = gap
        if total < x:
            left += 1
        else:
            right -= 1
    return abs(a + b - x) == best
