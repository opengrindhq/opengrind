def check(args, expected, actual):
    if expected == [-1]:
        return actual == [-1]
    if not actual or actual == [-1] or actual[0] != expected[0]:
        return False
    route = actual[1:]
    if route[0] != 1 or route[-1] != args["n"]:
        return False
    cheapest = {}
    for a, b, w in args["edges"]:
        for pair in ((a, b), (b, a)):
            if pair not in cheapest or w < cheapest[pair]:
                cheapest[pair] = w
    total = 0
    for u, v in zip(route, route[1:]):
        if (u, v) not in cheapest:
            return False
        total += cheapest[(u, v)]
    return total == actual[0]
