def coin_to_flip(board: list[list[int]], secret: int) -> int:
    for flip in range(-1, 64):  # -1 flips nothing
        # The cells that show heads after this flip: the flipped coin shows its other side.
        heads = [n for n in range(64) if (board[n // 8][n % 8] == 1) != (n == flip)]
        value = 0
        for number in heads:
            value ^= number
        if value == secret:
            return flip
    return -1
