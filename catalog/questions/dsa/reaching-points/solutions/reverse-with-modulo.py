def reaching_points(sx: int, sy: int, tx: int, ty: int) -> bool:
    # Undo moves from the target. Taking the smaller coordinate away again and again is one remainder.
    while tx > sx and ty > sy and tx != ty:
        if tx > ty:
            tx %= ty
        else:
            ty %= tx
    if tx == sx and ty == sy:
        return True
    # One coordinate is at its start: the other must be a whole number of steps above its start.
    if tx == sx:
        return ty > sy and (ty - sy) % tx == 0
    if ty == sy:
        return tx > sx and (tx - sx) % ty == 0
    return False
