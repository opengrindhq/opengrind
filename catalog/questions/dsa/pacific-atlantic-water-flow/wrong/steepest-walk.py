def pacific_atlantic(heights: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: follows only the lowest neighbour at each step, so one path is all that gets checked.
    rows, cols = len(heights), len(heights[0])
    result = []
    for r in range(rows):
        for c in range(cols):
            x, y = r, c
            path = {(x, y)}
            while True:
                lowest = None
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < rows and 0 <= ny < cols and heights[nx][ny] <= heights[x][y]:
                        if lowest is None or heights[nx][ny] < heights[lowest[0]][lowest[1]]:
                            lowest = (nx, ny)
                if lowest is None or lowest in path:
                    break
                x, y = lowest
                path.add(lowest)
            to_pacific = any(i == 0 or j == 0 for i, j in path)
            to_atlantic = any(i == rows - 1 or j == cols - 1 for i, j in path)
            if to_pacific and to_atlantic:
                result.append([r, c])
    return result
