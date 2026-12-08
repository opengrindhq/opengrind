def reaching_points(sx: int, sy: int, tx: int, ty: int) -> bool:
    # Undo one move at a time: the larger coordinate was the one just added to.
    while tx >= sx and ty >= sy:
        if tx == sx and ty == sy:
            return True
        if tx == ty:
            return False
        if tx > ty:
            tx -= ty
        else:
            ty -= tx
    return False
