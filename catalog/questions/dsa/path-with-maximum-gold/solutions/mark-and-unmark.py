def get_maximum_gold(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    visited = [[False] * cols for _ in range(rows)]

    def best_from(r: int, c: int, gold: int) -> int:
        # The most gold a walk can collect from (r, c) onward. The cell is marked while its
        # branch is explored, then unmarked so other routes can use it.
        visited[r][c] = True
        best = 0
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] > 0 and not visited[nr][nc]:
                best = max(best, best_from(nr, nc, grid[nr][nc]))
        visited[r][c] = False
        return gold + best

    answer = 0
    for row in range(rows):
        for col in range(cols):
            if grid[row][col] > 0:
                total = best_from(row, col, grid[row][col])
                answer = max(answer, total)
    return answer
