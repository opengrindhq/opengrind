def check(args, expected, actual):
    words, k = args["words"], args["k"]
    if expected == "":
        return actual == ""
    if not isinstance(actual, str) or actual == "":
        return False
    if sorted(actual) != [chr(97 + i) for i in range(k)]:
        return False
    pos = {c: i for i, c in enumerate(actual)}
    for a, b in zip(words, words[1:]):
        for x, y in zip(a, b):
            if x != y:
                if pos[x] > pos[y]:
                    return False
                break
        else:
            if len(a) > len(b):
                return False
    return True
