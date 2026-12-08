def check(args, expected, actual):
    if not expected:
        return actual == []
    if not isinstance(actual, list) or len(actual) < 3:
        return False
    if actual[0] != expected[0] or actual[1] != expected[1]:
        return False
    path = actual[2:]
    if path[0] != args['source'] or path[-1] != args['destination']:
        return False
    best = {}
    for u, v, w in args['edges']:
        key = (min(u, v), max(u, v))
        if key not in best or w < best[key]:
            best[key] = w
    top = 0
    total = 0
    for a, b in zip(path, path[1:]):
        key = (min(a, b), max(a, b))
        if key not in best:
            return False
        top = max(top, best[key])
        total += best[key]
    return top == expected[0] and total == expected[1]
