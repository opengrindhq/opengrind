def max_rectangle_area(x_coord, y_coord):
    points = sorted(zip(x_coord, y_coord))
    present = set(points)
    best = -1
    # Take each point as the bottom left corner.
    for left, bottom in points:
        # The top right corners that give a rectangle: the other two corners must be points too.
        corners = [(x, y) for x, y in points if left < x and bottom < y and (left, y) in present and (x, bottom) in present]
        for right, top in corners:
            area = (right - left) * (top - bottom)
            # Points inside or on the edges, besides the four corners.
            others = sum([left <= x <= right and bottom <= y <= top for x, y in points]) - 4
            if others == 0:
                best = max(best, area)
    return best
