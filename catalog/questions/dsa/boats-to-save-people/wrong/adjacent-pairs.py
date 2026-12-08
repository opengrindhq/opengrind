def num_rescue_boats(people, limit):
    # Wrong on purpose: pair sorted neighbours two by two and never pair across the pairs.
    weights = sorted(people)
    boats = 0
    for i in range(0, len(weights), 2):
        if i + 1 < len(weights) and weights[i] + weights[i + 1] <= limit:
            boats += 1
        elif i + 1 < len(weights):
            boats += 2
        else:
            boats += 1
    return boats
