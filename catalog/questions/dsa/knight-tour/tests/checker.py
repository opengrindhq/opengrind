def check(args, expected, actual):
    n = args['n']
    m = args['m']
    if not isinstance(actual, list) or len(actual) != n:
        return False
    for row in actual:
        if not isinstance(row, list) or len(row) != m:
            return False
    values = [v for row in actual for v in row]
    if all(v == -1 for row in expected for v in row):
        return all(v == -1 for v in values)
    total = n * m
    if sorted(values) != list(range(1, total + 1)):
        return False
    where = {}
    for i in range(n):
        for j in range(m):
            where[actual[i][j]] = (i, j)
    if where[1] != (0, 0):
        return False
    for v in range(1, total):
        r1, c1 = where[v]
        r2, c2 = where[v + 1]
        if (abs(r1 - r2), abs(c1 - c2)) not in ((1, 2), (2, 1)):
            return False
    return True
