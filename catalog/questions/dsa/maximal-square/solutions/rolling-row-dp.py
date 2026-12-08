def maximal_square(matrix):
    rows = len(matrix)
    cols = len(matrix[0])
    previous = [0] * (cols + 1)
    best = 0
    for r in range(rows):
        current = [0] * (cols + 1)
        for c in range(cols):
            if matrix[r][c] == "1":
                current[c + 1] = min(previous[c], previous[c + 1], current[c]) + 1
                best = max(best, current[c + 1])
        previous = current
    return best * best
