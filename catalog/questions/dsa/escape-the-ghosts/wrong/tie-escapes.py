def escape_ghosts(ghosts, target):
    # Wrong on purpose: a ghost that reaches the target at the same moment as you is treated as harmless.
    mine = abs(target[0]) + abs(target[1])
    for x, y in ghosts:
        if abs(x - target[0]) + abs(y - target[1]) < mine:
            return False
    return True
