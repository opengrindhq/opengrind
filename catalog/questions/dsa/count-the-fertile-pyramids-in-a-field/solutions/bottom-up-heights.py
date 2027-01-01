def count_pyramids(grid):
    rows = len(grid)
    cols = len(grid[0])

    def count_apexes(first, step):
        # Walk the rows from `first`, where the widest rows lie, toward the apexes. `below` and `height` have a
        # zero added at each end, so a cell on the edge sees barren ground outside the plot.
        below = [0] * (cols + 2)
        total = 0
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

    # Pyramids from the bottom row up, then inverse pyramids from the top row down.
    return count_apexes(rows - 1, -1) + count_apexes(0, 1)
