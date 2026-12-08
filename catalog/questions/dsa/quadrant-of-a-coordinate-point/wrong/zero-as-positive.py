def quadrant(x: int, y: int) -> str:
    # Wrong on purpose: zero counts as positive, so the axes are never reported.
    if x >= 0 and y >= 0:
        return '1st Quadrant'
    if x < 0 and y >= 0:
        return '2nd Quadrant'
    if x < 0 and y < 0:
        return '3rd Quadrant'
    return '4th Quadrant'
