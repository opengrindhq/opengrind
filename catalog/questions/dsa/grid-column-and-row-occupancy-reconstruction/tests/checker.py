def check(args, expected, actual):
    # Accept any grid that matches the counts. An empty list means no grid fits.
    if expected == []:
        return actual == []
    counts = args["column_counts"]
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    top_row, bottom_row = actual
    if len(top_row) != len(counts) or len(bottom_row) != len(counts):
        return False
    for i, c in enumerate(counts):
        if top_row[i] not in (0, 1) or bottom_row[i] not in (0, 1):
            return False
        if top_row[i] + bottom_row[i] != c:
            return False
    return sum(top_row) == args["top"] and sum(bottom_row) == args["bottom"]
