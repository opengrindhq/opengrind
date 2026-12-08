def reach_number(target):
    target = abs(target)
    total = 0
    moves = 0
    while total < target:
        moves += 1
        total += moves
    return moves
