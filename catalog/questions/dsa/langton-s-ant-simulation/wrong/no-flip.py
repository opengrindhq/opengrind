def simulate_ant(mat: list[list[int]], start_row: int, start_col: int, moves: int) -> list[int]:
    # Wrong on purpose: the ant turns and steps, but never flips the cell it leaves.
    n = len(mat)
    dr = [0, 1, 0, -1]
    dc = [1, 0, -1, 0]
    row, col, facing = start_row, start_col, 0
    for _ in range(moves):
        value = mat[row][col]
        if value == 1:
            facing = (facing + 1) % 4
        else:
            facing = (facing + 3) % 4
        row += dr[facing]
        col += dc[facing]
        if row < 0 or row >= n or col < 0 or col >= n:
            return [-1, -1]
    return [row, col]
