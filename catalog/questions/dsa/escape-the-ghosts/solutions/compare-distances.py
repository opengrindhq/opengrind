def escape_ghosts(ghosts, target):
    mine = abs(target[0]) + abs(target[1])
    for i, (x, y) in enumerate(ghosts):
        dx = abs(x - target[0])
        dy = abs(y - target[1])
        theirs = dx + dy
        if theirs <= mine:
            return False
    return True
