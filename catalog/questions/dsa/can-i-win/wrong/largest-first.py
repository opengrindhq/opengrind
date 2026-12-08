def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    # Wrong on purpose: both players always take the largest number left; whoever reaches the target first wins.
    pool = list(range(max_choosable_integer, 0, -1))
    total = 0
    turn = 0
    while pool:
        total += pool.pop(0)
        if total >= desired_total:
            return turn == 0
        turn ^= 1
    return False
