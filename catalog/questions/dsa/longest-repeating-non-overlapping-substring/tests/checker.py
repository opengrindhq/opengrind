def check(args, expected, actual):
    s = args["s"]
    if expected == "-1":
        return actual == "-1"
    if not isinstance(actual, str) or actual == "-1":
        return False
    length = len(actual)
    if length == 0 or length != len(expected):
        return False
    starts = [i for i in range(len(s) - length + 1) if s[i:i + length] == actual]
    return len(starts) > 0 and starts[-1] - starts[0] >= length
