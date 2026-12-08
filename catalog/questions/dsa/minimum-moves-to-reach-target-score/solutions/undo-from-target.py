def min_moves(target: int, max_doubles: int) -> int:
    moves = 0
    # Undo a doubling by halving when the value is even, otherwise undo an add by subtracting 1.
    while target > 1 and max_doubles > 0:
        if target % 2 == 1:
            target -= 1
        else:
            target //= 2
            max_doubles -= 1
        moves += 1
    # No doublings are left, so the counter climbs from 1 to the remaining value by single additions.
    return moves + target - 1
