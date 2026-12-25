def min_operations(n: int) -> int:
    moves = 0
    for i in range(n):
        box = 2 * i + 1
        # Every box ends on n, so a box above n gives away its excess, one unit per move.
        excess = max(0, box - n)
        moves += excess
    return moves
