def min_moves(target: int, max_doubles: int) -> int:
    moves = 0
    while target > 1 and max_doubles > 0:
        moves += 1
        if target % 2 == 1:
            # Doubling never gives an odd number, so the last move was an add. Undo it.
            target -= 1
        else:
            # Undo a doubling now: spent on a smaller number, it would skip less.
            max_doubles -= 1
            target //= 2
    # Either the target is back at 1, or only adds are left to climb from 1 to it.
    adds = target - 1
    total = moves + adds
    return total
