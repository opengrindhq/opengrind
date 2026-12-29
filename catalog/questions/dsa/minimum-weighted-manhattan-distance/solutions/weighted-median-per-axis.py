def min_total_cost(xs, ys, num_people):
    total = sum(num_people)
    x_pairs = sorted(zip(xs, num_people))
    y_pairs = sorted(zip(ys, num_people))
    spot = []
    for pairs in (x_pairs, y_pairs):
        behind = 0
        for coord, weight in pairs:
            behind += weight  # the weight at or before this coordinate
            ahead = total - behind  # the weight after it
            # One step further would cost `behind` more and save `ahead`.
            if behind >= ahead:
                spot.append(coord)
                break
    best_x, best_y = spot
    cost = 0
    for x, y, weight in zip(xs, ys, num_people):
        across = abs(x - best_x)
        down = abs(y - best_y)
        distance = across + down
        piece = weight * distance
        cost += piece
    return cost
