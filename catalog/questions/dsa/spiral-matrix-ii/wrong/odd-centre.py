def generate_matrix(n):
    # Wrong on purpose: fills one ring for each half of the side, so the centre of an odd square is never reached.
    grid = [[0] * n for _ in range(n)]
    value = 1
    for layer in range(n // 2):
        top, left = layer, layer
        bottom, right = n - 1 - layer, n - 1 - layer
        for col in range(left, right):
            grid[top][col] = value
            value += 1
        for row in range(top, bottom):
            grid[row][right] = value
            value += 1
        for col in range(right, left, -1):
            grid[bottom][col] = value
            value += 1
        for row in range(bottom, top, -1):
            grid[row][left] = value
            value += 1
    return grid
