def check(args, expected, actual):
    arr = args["arr"]
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    counts = {}
    for i in range(len(arr) - 1):
        pair = (arr[i], arr[i + 1])
        counts[pair] = counts.get(pair, 0) + 1
    best = max(counts.values())
    return counts.get((actual[0], actual[1]), 0) == best
