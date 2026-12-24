def num_rescue_boats(people, limit):
    weights = sorted(people)
    light, heavy = 0, len(weights) - 1
    boats = 0
    while light <= heavy:
        lightest = weights[light]
        heaviest = weights[heavy]
        total = lightest + heaviest
        # The heaviest person always takes a boat; the lightest joins them only if the pair fits.
        if total <= limit:
            light += 1
        heavy -= 1
        boats += 1
    return boats
