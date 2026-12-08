def fill_knapsack(m, capacity, weights, colors):
    room = capacity
    for color in range(1, m + 1):
        fits = [w for w, c in zip(weights, colors) if c == color and w <= room]
        if not fits:
            return -1
        room -= max(fits)
    return room
