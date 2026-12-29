def min_path_cost(grid: list[list[int]]) -> int:
    # Wrong on purpose: always step to the cheapest cell in reach, without looking any further.
    n, m = len(grid), len(grid[0])
    r = n - 1
    total = grid[r][0]
    for c in range(1, m):
        # Rows too far up to get back down to the corner in time are left out.
        in_reach = [nr for nr in (r - 1, r, r + 1) if 0 <= nr < n and n - 1 - nr <= m - 1 - c]
        cost, r = min((grid[nr][c], nr) for nr in in_reach)
        total += cost
    return total
