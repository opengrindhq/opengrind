def split_best(ending, starting):
    lines = len(ending)
    # before[cut]: the largest square inside the first `cut` lines.
    before = [0] * (lines + 1)
    for line in range(1, lines + 1):
        before[line] = max(before[line - 1], max(ending[line - 1]))
    # after[cut]: the largest square inside the other lines.
    after = [0] * (lines + 1)
    for line in range(lines - 1, -1, -1):
        after[line] = max(after[line + 1], max(starting[line]))
    best = 0
    for cut in range(1, lines):
        side_before = before[cut]
        side_after = after[cut]
        pair = min(side_before, side_after)
        best = max(best, pair)
    return best


def transpose(table):
    return [list(row) for row in zip(*table)]


def largest_square_pair(grid: list[list[bool]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # ends[r][c]: side of the largest usable square whose bottom-right cell is (r, c).
    ends = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c]:
                smallest = 0
                if r > 0 and c > 0:
                    up = ends[r - 1][c]
                    left = ends[r][c - 1]
                    up_left = ends[r - 1][c - 1]
                    smallest = min(up, left, up_left)
                ends[r][c] = smallest + 1
    # starts[i][j]: the same, for the square whose top-left cell is (i, j).
    starts = [[0] * cols for _ in range(rows)]
    for i in range(rows - 1, -1, -1):
        for j in range(cols - 1, -1, -1):
            if grid[i][j]:
                starts[i][j] = 1
                if i + 1 < rows and j + 1 < cols:
                    starts[i][j] += min(starts[i + 1][j], starts[i][j + 1], starts[i + 1][j + 1])
    by_rows = split_best(ends, starts)
    by_cols = split_best(transpose(ends), transpose(starts))
    return max(by_rows, by_cols)
