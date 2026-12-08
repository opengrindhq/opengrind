def fill_knapsack(m, capacity, weights, colors):
    groups = [[] for _ in range(m)]
    for w, c in zip(weights, colors):
        groups[c - 1].append(w)

    def smallest_room(color, room):
        # The smallest room left once one stone of every color from this one on is picked, or None.
        if color == m:
            return room
        options = [smallest_room(color + 1, room - w) for w in groups[color] if w <= room]
        options = [o for o in options if o is not None]
        return min(options) if options else None

    result = smallest_room(0, capacity)
    return -1 if result is None else result
