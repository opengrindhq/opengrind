def cherry_pickup(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    def walk(row: int, a: int, b: int) -> int:
        # The most cherries from this row down, with the robots in columns a and b.
        here = grid[row][a] if a == b else grid[row][a] + grid[row][b]
        if row == rows - 1:
            return here
        below = 0
        for x in range(max(0, a - 1), min(cols - 1, a + 1) + 1):
            for y in range(max(0, b - 1), min(cols - 1, b + 1) + 1):
                below = max(below, walk(row + 1, x, y))
        total = here + below
        return total

    answer = walk(0, 0, cols - 1)
    return answer
