def check(args, expected, actual):
    # Many matrices can fit, so check the rules rather than matching the reference answer.
    upper, lower, colsum = args["upper"], args["lower"], args["colsum"]
    twos = sum(1 for c in colsum if c == 2)
    fits = sum(colsum) == upper + lower and twos <= min(upper, lower)
    if not fits:
        return actual == []
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    top, bottom = actual
    if len(top) != len(colsum) or len(bottom) != len(colsum):
        return False
    if any(v not in (0, 1) for v in top + bottom):
        return False
    if sum(top) != upper or sum(bottom) != lower:
        return False
    return all(top[i] + bottom[i] == colsum[i] for i in range(len(colsum)))
