def check(args, expected, actual):
    # Many matrices fit. Any one whose rows and columns add to the given totals, with no negative cell, is right.
    rows, cols = args["row_sum"], args["col_sum"]
    if not isinstance(actual, list) or len(actual) != len(rows):
        return False
    for row in actual:
        if not isinstance(row, list) or len(row) != len(cols):
            return False
        if any(not isinstance(v, int) or isinstance(v, bool) or v < 0 for v in row):
            return False
    if [sum(row) for row in actual] != rows:
        return False
    return [sum(actual[i][j] for i in range(len(rows))) for j in range(len(cols))] == cols
