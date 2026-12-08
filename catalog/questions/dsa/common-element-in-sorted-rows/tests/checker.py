def check(args, expected, actual):
    matrix = args['matrix']
    common = set(matrix[0])
    for row in matrix[1:]:
        common &= set(row)
    if actual == -1:
        return not common
    return actual in common
