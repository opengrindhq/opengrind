def pacific_atlantic(heights: list[list[int]]) -> list[list[int]]:
    rows, cols = len(heights), len(heights[0])
    result = []
    for r in range(rows):
        for c in range(cols):
            # Search downhill from this one cell, starting from nothing each time.
            reached = {(r, c)}
            stack = [(r, c)]
            while stack:
                x, y = stack.pop()
                # A side neighbour not reached yet and not higher takes this cell's water.
                joined = [
                    (nx, ny)
                    for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1))
                    if 0 <= nx < rows
                    and 0 <= ny < cols
                    and (nx, ny) not in reached
                    and heights[nx][ny] <= heights[x][y]
                ]
                reached.update(joined)
                stack.extend(joined)
            to_pacific = any(x == 0 or y == 0 for x, y in reached)
            to_atlantic = any(x == rows - 1 or y == cols - 1 for x, y in reached)
            if to_pacific and to_atlantic:
                result.append([r, c])
    return result
