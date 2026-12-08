def check(args, expected, actual):
    n = args['n']
    if n == 2:
        return actual == []
    if not isinstance(actual, list) or len(actual) != n:
        return False
    if any(not isinstance(row, list) or len(row) != n for row in actual):
        return False
    if sorted(v for row in actual for v in row) != list(range(1, n * n + 1)):
        return False
    total = n * (n * n + 1) // 2
    if any(sum(row) != total for row in actual):
        return False
    if any(sum(actual[i][j] for i in range(n)) != total for j in range(n)):
        return False
    if sum(actual[i][i] for i in range(n)) != total:
        return False
    return sum(actual[i][n - 1 - i] for i in range(n)) == total
