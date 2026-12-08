def coin_to_flip(board: list[list[int]], secret: int) -> int:
    # Wrong on purpose: never returns -1, so a board that already decodes correctly gets a flip of cell 0.
    value = 0
    for r in range(8):
        for c in range(8):
            if board[r][c]:
                value ^= r * 8 + c
    return value ^ secret
