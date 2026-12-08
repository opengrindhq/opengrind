def check(args, expected, actual):
    # Any balanced set is right, so the answer is judged by its rules, not by matching the reference.
    grid = args["grid"]
    if expected == []:
        return actual == []
    if not isinstance(actual, list) or actual == [] or actual != sorted(set(actual)):
        return False
    if any(i < 0 or i >= len(grid) for i in actual):
        return False
    k = len(actual)
    return all(sum(grid[i][j] for i in actual) <= k // 2 for j in range(len(grid[0])))
