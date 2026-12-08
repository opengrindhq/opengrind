def reaching_points(sx: int, sy: int, tx: int, ty: int) -> bool:
    # Wrong on purpose: once one coordinate matches its start, it accepts without checking the other one's gap.
    while tx > sx and ty > sy and tx != ty:
        if tx > ty:
            tx %= ty
        else:
            ty %= tx
    return (tx == sx and ty >= sy) or (ty == sy and tx >= sx)
