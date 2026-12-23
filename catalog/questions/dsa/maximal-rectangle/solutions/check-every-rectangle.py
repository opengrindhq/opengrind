def maximal_rectangle(matrix: list[list[str]]) -> int:
    rows, cols = len(matrix), len(matrix[0])
    best = 0
    for r1 in range(rows):
        for c1 in range(cols):
            largest, tall, wide = 0, 0, 0  # the largest rectangle with this top-left corner
            for r2 in range(r1, rows):
                for c2 in range(c1, cols):
                    if all(matrix[r][c] == "1" for r in range(r1, r2 + 1) for c in range(c1, c2 + 1)):
                        height = r2 - r1 + 1
                        width = c2 - c1 + 1
                        area = height * width
                        if area > largest:
                            largest, tall, wide = area, height, width
            best = max(best, largest)
    return best
