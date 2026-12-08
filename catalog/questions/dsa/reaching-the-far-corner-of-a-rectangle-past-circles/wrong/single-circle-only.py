def can_reach_corner(x_corner, y_corner, circles):
    X, Y = x_corner, y_corner
    for x, y, r in circles:
        cx, cy = min(x, X), min(y, Y)
        r2 = r * r
        touches_top_left = min(x * x + (y - cy) ** 2, (y - Y) ** 2 + (x - cx) ** 2) <= r2
        touches_bottom_right = min(y * y + (x - cx) ** 2, (x - X) ** 2 + (y - cy) ** 2) <= r2
        if touches_top_left and touches_bottom_right:
            return False
    return True
