def can_reach(grid: list[list[int]], x: int, y: int) -> bool:
    n = len(grid)

    def search(r, c):
        # Can the robot get from this cell to the target?
        if r == n or c == n or grid[r][c] == 0:
            return False  # off the grid, or an obstacle
        if r == x and c == y:
            return True  # the target itself
        move = "down"
        if search(r + 1, c):
            return True
        move = "right"
        return search(r, c + 1)

    answer = search(0, 0)
    return answer
