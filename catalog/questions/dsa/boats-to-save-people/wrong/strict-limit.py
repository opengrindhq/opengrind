def num_rescue_boats(people, limit):
    # Wrong on purpose: a pair shares a boat only if its total is strictly under the limit.
    weights = sorted(people)
    light, heavy = 0, len(weights) - 1
    boats = 0
    while light <= heavy:
        if weights[light] + weights[heavy] < limit:
            light += 1
        heavy -= 1
        boats += 1
    return boats
