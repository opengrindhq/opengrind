def reaching_points(sx: int, sy: int, tx: int, ty: int) -> bool:
    # Wrong on purpose: it only accepts when the reductions land exactly on the start, so a final run of equal steps is missed.
    while tx > sx and ty > sy and tx != ty:
        if tx > ty:
            tx %= ty
        else:
            ty %= tx
    return tx == sx and ty == sy
