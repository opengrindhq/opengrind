def check(args, expected, actual):
    edges = args["edges"]
    if expected == [-1]:
        return actual == [-1]
    if not isinstance(actual, list) or len(actual) != len(edges) + 1:
        return False
    unused = {}
    for u, v in edges:
        key = (min(u, v), max(u, v))
        unused[key] = unused.get(key, 0) + 1
    for a, b in zip(actual, actual[1:]):
        key = (min(a, b), max(a, b))
        if unused.get(key, 0) == 0:
            return False
        unused[key] -= 1
    return all(count == 0 for count in unused.values())
