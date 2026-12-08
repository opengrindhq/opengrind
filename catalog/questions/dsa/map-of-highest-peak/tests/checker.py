def check(args, expected, actual):
    """Many height maps are right, so check the rules and the peak instead of comparing grids."""
    water = args["is_water"]
    m, n = len(water), len(water[0])
    if not isinstance(actual, list) or len(actual) != m:
        return False
    for i in range(m):
        if not isinstance(actual[i], list) or len(actual[i]) != n:
            return False
        for j in range(n):
            h = actual[i][j]
            if not isinstance(h, int) or h < 0:
                return False
            if water[i][j] == 1 and h != 0:
                return False
    for i in range(m):
        for j in range(n):
            for x, y in ((i + 1, j), (i, j + 1)):
                if x < m and y < n and abs(actual[i][j] - actual[x][y]) > 1:
                    return False
    best = max(max(row) for row in expected)
    return max(max(row) for row in actual) == best
