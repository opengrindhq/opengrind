def num_rescue_boats(people, limit):
    weights = sorted(people)
    light, heavy = 0, len(weights) - 1
    boats = 0
    while light <= heavy:
        # The heaviest person always takes a boat; the lightest joins them only if the pair fits.
        if weights[light] + weights[heavy] <= limit:
            light += 1
        heavy -= 1
        boats += 1
    return boats
