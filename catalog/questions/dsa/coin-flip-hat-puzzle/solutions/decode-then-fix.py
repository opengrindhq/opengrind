def coin_to_flip(board: list[list[int]], secret: int) -> int:
    value = 0
    for r in range(8):
        for c in range(8):
            if board[r][c]:
                number = r * 8 + c
                value ^= number
    gap = value ^ secret  # the digits still wrong, which is also the cell that fixes them
    return gap if gap else -1
