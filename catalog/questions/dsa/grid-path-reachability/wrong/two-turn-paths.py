def can_reach(grid: list[list[int]], x: int, y: int) -> bool:
    # Wrong on purpose: only the two paths that turn once are tried.
    def clear(cells):
        return all(grid[r][c] == 1 for r, c in cells)
    top_then_down = [(0, c) for c in range(y + 1)] + [(r, y) for r in range(1, x + 1)]
    down_then_right = [(r, 0) for r in range(x + 1)] + [(x, c) for c in range(1, y + 1)]
    return clear(top_then_down) or clear(down_then_right)
