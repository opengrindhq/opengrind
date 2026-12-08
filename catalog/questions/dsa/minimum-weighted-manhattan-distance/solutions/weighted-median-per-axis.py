def min_total_cost(xs, ys, num_people):
    def axis_cost(coords, weights):
        pairs = sorted(zip(coords, weights))
        total = sum(weights)
        running = 0
        best = pairs[0][0]
        for c, w in pairs:
            running += w
            if 2 * running >= total:
                best = c
                break
        return sum(w * abs(c - best) for c, w in pairs)
    return axis_cost(xs, num_people) + axis_cost(ys, num_people)
