def min_path_sum(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    def walk(r: int, c: int) -> int:
        # The smallest total from this cell to the finish, counting both.
        value = grid[r][c]
        if r == rows - 1 and c == cols - 1:
            total = value  # the finish: nothing left to add
            return total
        best = None
        if r + 1 < rows:
            move = "down"
            down = walk(r + 1, c)
            best = down
        if c + 1 < cols:
            move = "right"
            right = walk(r, c + 1)
            best = right if best is None else min(best, right)
        total = value + best
        return total

    answer = walk(0, 0)
    return answer
