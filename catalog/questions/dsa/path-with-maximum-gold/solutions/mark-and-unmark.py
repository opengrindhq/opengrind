def get_maximum_gold(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    visited = [[False] * cols for _ in range(rows)]

    def best_from(r: int, c: int) -> int:
        # The most gold a walk can collect from (r, c) onward. The cell is marked while its
        # branch is explored, then unmarked so other routes can use it.
        visited[r][c] = True
        best = 0
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] > 0 and not visited[nr][nc]:
                best = max(best, best_from(nr, nc))
        visited[r][c] = False
        return grid[r][c] + best

    answer = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] > 0:
                answer = max(answer, best_from(r, c))
    return answer
