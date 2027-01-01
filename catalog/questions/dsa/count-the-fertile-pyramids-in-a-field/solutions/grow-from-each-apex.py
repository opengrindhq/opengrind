def count_pyramids(grid):
    rows = len(grid)
    cols = len(grid[0])

    def grow(r, c, step):
        # How many rows fit, starting at a fertile apex and moving by `step`, each row one cell wider on both sides.
        height = 1
        while True:
            row = r + height * step
            left = c - height
            right = c + height
            if row < 0 or row >= rows or left < 0 or right >= cols:
                return height
            for col in range(left, right + 1):
                if not grid[row][col]:
                    return height
            height += 1

    count = 0
    for r in range(rows):
        for c in range(cols):
            added = 0
            if grid[r][c]:
                pyramid = grow(r, c, 1)
                inverse = grow(r, c, -1)
                added = (pyramid - 1) + (inverse - 1)
            count += added
    return count
