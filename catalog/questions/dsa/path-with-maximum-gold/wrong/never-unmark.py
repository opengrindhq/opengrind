def get_maximum_gold(grid: list[list[int]]) -> int:
    # Wrong on purpose: a cell stays marked after its branch is done, so later branches and starts skip it.
    rows, cols = len(grid), len(grid[0])
    visited = [[False] * cols for _ in range(rows)]

    def best_from(r: int, c: int, gold: int) -> int:
        visited[r][c] = True
        best = 0
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] > 0 and not visited[nr][nc]:
                best = max(best, best_from(nr, nc, grid[nr][nc]))
        return gold + best

    answer = 0
    for row in range(rows):
        for col in range(cols):
            if grid[row][col] > 0 and not visited[row][col]:
                total = best_from(row, col, grid[row][col])
                answer = max(answer, total)
    return answer
