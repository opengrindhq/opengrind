def maximal_square(matrix):
    rows = len(matrix)
    cols = len(matrix[0])
    previous = [0] * (cols + 1)
    best = 0
    for r in range(rows):
        current = [0] * (cols + 1)
        for c in range(cols):
            side = 0
            if matrix[r][c] == "1":
                above = previous[c + 1]
                left = current[c]
                diagonal = previous[c]
                smallest = min(above, left, diagonal)
                side = smallest + 1
            current[c + 1] = side
            best = max(best, side)
        previous = current
    return best * best
