def count_ships(sea, top_right, bottom_left):
    x1, y1 = bottom_left
    x2, y2 = top_right
    if x1 > x2 or y1 > y2 or not sea.has_ships([x2, y2], [x1, y1]):
        return 0
    if x1 == x2 and y1 == y2:
        return 1
    mx = (x1 + x2) // 2
    my = (y1 + y2) // 2
    # Four parts that cover the rectangle exactly, with no point in two of them.
    return (count_ships(sea, [mx, my], [x1, y1])
            + count_ships(sea, [x2, my], [mx + 1, y1])
            + count_ships(sea, [mx, y2], [x1, my + 1])
            + count_ships(sea, [x2, y2], [mx + 1, my + 1]))
