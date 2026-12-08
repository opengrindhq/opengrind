def count_ships(sea, top_right, bottom_left):
    if top_right[0] < bottom_left[0] or top_right[1] < bottom_left[1] or not sea.has_ships(top_right, bottom_left):
        return 0
    if top_right == bottom_left:
        return 1
    mx = (top_right[0] + bottom_left[0]) // 2
    my = (top_right[1] + bottom_left[1]) // 2
    return (count_ships(sea, [mx, my], bottom_left)
            + count_ships(sea, top_right, [mx + 1, my + 1])
            + count_ships(sea, [mx, top_right[1]], [bottom_left[0], my + 1])
            + count_ships(sea, [top_right[0], my], [mx + 1, bottom_left[1]]))
