def order_of_largest_plus_sign(n: int, mines: list[list[int]]) -> int:
    grid = [[1] * n for _ in range(n)]
    for mine_row, mine_col in mines:
        grid[mine_row][mine_col] = 0
    # order[r][c]: the order of the largest plus sign centred there.
    order = [[0] * n for _ in range(n)]
    best = 0
    for r in range(n):
        for c in range(n):
            k = 0
            # Ring k: the four cells k steps away from the centre, which must all hold ones.
            while (r - k >= 0 and r + k < n and c - k >= 0 and c + k < n
                   and grid[r - k][c] and grid[r + k][c] and grid[r][c - k] and grid[r][c + k]):
                k += 1
            order[r][c] = k
            best = max(best, k)
    return best
