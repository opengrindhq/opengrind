def min_path_cost(grid: list[list[int]], move_cost: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    cost = grid[0][:]  # a walk that stops in the top row is just that cell
    for r in range(1, m):
        above = cost  # the least total of a walk down to each cell of the row above
        cost = [0] * n
        for j in range(n):
            cheapest = float("inf")
            for i in range(n):
                value = grid[r - 1][i]
                price = move_cost[value][j]  # set by the value left and the column landed in
                way_in = above[i] + price
                cheapest = min(cheapest, way_in)
            cost[j] = cheapest + grid[r][j]
    answer = min(cost)
    return answer
