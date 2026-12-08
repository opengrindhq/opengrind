def min_total_cost(xs, ys, num_people):
    # Wrong on purpose: the spot is the middle coordinate, chosen without looking at the weights.
    def axis_cost(coords, weights):
        middle = sorted(coords)[len(coords) // 2]
        return sum(w * abs(c - middle) for c, w in zip(coords, weights))
    return axis_cost(xs, num_people) + axis_cost(ys, num_people)
