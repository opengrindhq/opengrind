def get_maximum_gold(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    def best_from(r: int, c: int, gold: int, seen: frozenset) -> int:
        # The most gold a walk can collect from (r, c) onward, given the cells already used.
        best = 0
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] > 0 and (nr, nc) not in seen:
                best = max(best, best_from(nr, nc, grid[nr][nc], seen | {(nr, nc)}))
        return gold + best

    answer = 0
    for row in range(rows):
        for col in range(cols):
            if grid[row][col] > 0:
                total = best_from(row, col, grid[row][col], frozenset({(row, col)}))
                before = answer
                answer = max(before, total)
    return answer
