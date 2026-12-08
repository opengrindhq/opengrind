def maximal_square(matrix):
    rows = len(matrix)
    cols = len(matrix[0])
    best = 0
    for r in range(rows):
        for c in range(cols):
            size = 0
            while r + size < rows and c + size < cols:
                side = size + 1
                if all(matrix[i][j] == "1" for i in range(r, r + side) for j in range(c, c + side)):
                    size = side
                else:
                    break
            best = max(best, size)
    return best * best
