def num_rescue_boats(people, limit):
    left = sorted(people, reverse=True)
    boats = 0
    while left:
        heaviest = left.pop(0)
        for k in range(len(left)):
            if heaviest + left[k] <= limit:
                left.pop(k)
                break
        boats += 1
    return boats
