def count_pyramids(grid: list[list[int]]) -> int:
    # Wrong on purpose: a cell only looks at the cell straight below it, not at the two diagonal cells.
    def count_apexes(rows):
        width = len(rows[0])
        below = [0] * (width + 2)
        total = 0
        for row in rows:
            height = [0] * (width + 2)
            for c in range(width):
                if row[c]:
                    height[c + 1] = 1 + below[c + 1]
                    total += height[c + 1] - 1
            below = height
        return total

    return count_apexes(grid[::-1]) + count_apexes(grid)
