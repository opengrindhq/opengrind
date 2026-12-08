def min_path_cost(grid: list[list[int]], move_cost: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])

    def cheapest_from(r: int, c: int) -> int:
        # Cheapest walk from cell (r, c) down to the bottom row, counting this cell's value.
        value = grid[r][c]
        if r == m - 1:
            return value
        return value + min(move_cost[value][j] + cheapest_from(r + 1, j) for j in range(n))

    return min(cheapest_from(0, c) for c in range(n))
