def min_path_sum(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    def walk(r: int, c: int) -> int:
        if r == rows - 1 and c == cols - 1:
            return grid[r][c]
        best = None
        if r + 1 < rows:
            best = walk(r + 1, c)
        if c + 1 < cols:
            right = walk(r, c + 1)
            best = right if best is None else min(best, right)
        return grid[r][c] + best

    return walk(0, 0)
