def num_rescue_boats(people, limit):
    left = sorted(people, reverse=True)
    boats = 0
    while left:
        heaviest = left.pop(0)
        partner = -1
        for k in range(len(left)):
            together = heaviest + left[k]
            if together <= limit:
                partner = k
                break
        if partner >= 0:
            left.pop(partner)
        boats += 1
    return boats
