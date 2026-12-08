def coin_to_flip(board: list[list[int]], secret: int) -> int:
    value = 0
    for r in range(8):
        for c in range(8):
            if board[r][c]:
                value ^= r * 8 + c
    gap = value ^ secret
    return gap if gap else -1
