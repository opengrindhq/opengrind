def escape_ghosts(ghosts, target):
    # Wrong on purpose: it compares straight-line distances, squared, but no one can step diagonally.
    mine = target[0] ** 2 + target[1] ** 2
    for x, y in ghosts:
        if (x - target[0]) ** 2 + (y - target[1]) ** 2 <= mine:
            return False
    return True
