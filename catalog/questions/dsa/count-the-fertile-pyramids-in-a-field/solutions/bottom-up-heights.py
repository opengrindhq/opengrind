def count_pyramids(grid):
    rows = len(grid)
    cols = len(grid[0])
    total = 0
    # Step -1 walks from the bottom row up, for pyramids. Step 1 walks from the top row down, for inverse pyramids.
    for step in (-1, 1):
        first = rows - 1 if step < 0 else 0
        # `below` holds the heights of the row just finished. A zero added at each end stands for the barren
        # ground outside the plot.
        below = [0] * (cols + 2)
        for i in range(rows):
            r = first + i * step
            height = [0] * (cols + 2)
            for c in range(cols):
                if grid[r][c]:
                    smallest = min(below[c], below[c + 1], below[c + 2])
                    height[c + 1] = smallest + 1
                    total += smallest
            below = height
    return total
