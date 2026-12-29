def min_path_cost(grid: list[list[int]], move_cost: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])

    def cheapest_from(r: int, value: int) -> int:
        # The least total from the cell in row r that holds value, down to the bottom row.
        if r == m - 1:
            return value
        way_on = float("inf")
        for j in range(n):
            price = move_cost[value][j]
            way_on = min(way_on, price + cheapest_from(r + 1, grid[r + 1][j]))
        total = value + way_on
        return total

    answer = min(cheapest_from(0, value) for value in grid[0])
    return answer
