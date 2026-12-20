def pacific_atlantic(heights: list[list[int]]) -> list[list[int]]:
    rows, cols = len(heights), len(heights[0])

    def climb(starts: list[tuple[int, int]]) -> set[tuple[int, int]]:
        # Water flows downhill, so climbing uphill from the ocean finds every cell that drains into it.
        reached = set(starts)
        stack = list(starts)
        while stack:
            x, y = stack.pop()
            # A side neighbour not reached yet and at least as high drains into this cell, so it joins the flood.
            joined = [
                (nx, ny)
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1))
                if 0 <= nx < rows
                and 0 <= ny < cols
                and (nx, ny) not in reached
                and heights[nx][ny] >= heights[x][y]
            ]
            reached.update(joined)
            stack.extend(joined)
        return reached

    pacific = [(0, c) for c in range(cols)] + [(r, 0) for r in range(1, rows)]
    from_pacific = climb(pacific)
    atlantic = [(rows - 1, c) for c in range(cols)] + [(r, cols - 1) for r in range(rows - 1)]
    from_atlantic = climb(atlantic)
    result = [
        [r, c]
        for r in range(rows)
        for c in range(cols)
        if (r, c) in from_pacific and (r, c) in from_atlantic
    ]
    return result
