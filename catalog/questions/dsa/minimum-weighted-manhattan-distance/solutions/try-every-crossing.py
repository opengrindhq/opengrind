def min_total_cost(xs, ys, num_people):
    best = None
    for y in sorted(set(ys)):
        for x in sorted(set(xs)):
            # What standing at (x, y) costs: the part paid along x, then the part paid along y.
            x_part = sum(weight * abs(px - x) for px, weight in zip(xs, num_people))
            y_part = sum(weight * abs(py - y) for py, weight in zip(ys, num_people))
            total = x_part + y_part
            if best is None or total < best:
                best = total
    return best
