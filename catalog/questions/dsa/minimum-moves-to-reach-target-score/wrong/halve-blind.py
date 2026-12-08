def min_moves(target: int, max_doubles: int) -> int:
    # Wrong on purpose: halves whenever the value is even and never checks the doubling limit.
    moves = 0
    while target > 1:
        if target % 2 == 0:
            target //= 2
        else:
            target -= 1
        moves += 1
    return moves + target - 1
