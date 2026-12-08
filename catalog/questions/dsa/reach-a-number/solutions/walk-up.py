def reach_number(target):
    target = abs(target)
    total = 0
    moves = 0
    while total < target or (total - target) % 2:
        moves += 1
        total += moves
    return moves
