def reach_number(target):
    goal = abs(target)
    total = 0
    moves = 0
    gap = -goal
    while gap < 0 or gap % 2:
        moves += 1
        total += moves
        gap = total - goal
    return moves
