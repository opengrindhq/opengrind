def count_ships(sea, top_right, bottom_left):
    # Wrong on purpose: asks about every single point of the rectangle, one question each.
    total = 0
    for x in range(bottom_left[0], top_right[0] + 1):
        for y in range(bottom_left[1], top_right[1] + 1):
            if sea.has_ships([x, y], [x, y]):
                total += 1
    return total
