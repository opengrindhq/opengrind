def escape_ghosts(ghosts, target):
    mine = abs(target[0]) + abs(target[1])
    for x, y in ghosts:
        if abs(x - target[0]) + abs(y - target[1]) <= mine:
            return False
    return True
