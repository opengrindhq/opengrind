def check(args, expected, actual):
    # Many arrangements are right. "" is right only when no arrangement can meet the rule.
    s, k = args["s"], args["k"]
    if expected == "":
        return actual == ""
    if actual == "" or sorted(actual) != sorted(s):
        return False
    last = {}
    for i, ch in enumerate(actual):
        if ch in last and i - last[ch] < k:
            return False
        last[ch] = i
    return True
