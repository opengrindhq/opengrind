def check(args, expected, actual):
    """True when `actual` is a rows-by-columns grid holding every node once, with edges exactly between neighbours."""
    n, edges = args["n"], args["edges"]
    if not isinstance(actual, list) or not actual or not all(isinstance(row, list) for row in actual):
        return False
    rows, cols = len(actual), len(actual[0])
    if any(len(row) != cols for row in actual) or rows * cols != n:
        return False
    where = {}
    for i, row in enumerate(actual):
        for j, v in enumerate(row):
            if not isinstance(v, int) or not 0 <= v < n or v in where:
                return False
            where[v] = (i, j)
    if len(where) != n:
        return False
    want = {(min(u, v), max(u, v)) for u, v in edges}
    got = set()
    for v, (i, j) in where.items():
        if j + 1 < cols:
            u = actual[i][j + 1]
            got.add((min(u, v), max(u, v)))
        if i + 1 < rows:
            u = actual[i + 1][j]
            got.add((min(u, v), max(u, v)))
    return got == want
