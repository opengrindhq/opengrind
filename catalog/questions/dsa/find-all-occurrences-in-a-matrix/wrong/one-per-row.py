def find_occurrences(matrix, target):
    # Wrong on purpose: stops each row at its first match.
    result = []
    for r, row in enumerate(matrix):
        for c, value in enumerate(row):
            if value == target:
                result.append([r, c])
                break
    return result
