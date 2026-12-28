def simulate_ant(mat: list[list[int]], start_row: int, start_col: int, moves: int) -> list[int]:
    n = len(mat)
    grid = [row[:] for row in mat]
    # Facing 0 is east; each right turn adds one, so 1 is south, 2 west, 3 north.
    dr = [0, 1, 0, -1]
    dc = [1, 0, -1, 0]
    row, col, facing = start_row, start_col, 0
    for _ in range(moves):
        value = grid[row][col]
        if value == 1:
            facing = (facing + 1) % 4
        else:
            facing = (facing + 3) % 4
        grid[row][col] ^= 1  # flip the cell the ant is about to leave
        row += dr[facing]
        col += dc[facing]
        if row < 0 or row >= n or col < 0 or col >= n:
            return [-1, -1]
    return [row, col]
