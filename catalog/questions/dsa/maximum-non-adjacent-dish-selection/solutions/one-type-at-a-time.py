def best_dish_type(dishes: list[int]) -> int:
    best, best_picks = -1, 0
    # Smaller types come first, so a later type must do strictly better to win.
    for kind in sorted(set(dishes)):
        picked = [0] * len(dishes)
        picks = 0
        for i in range(len(dishes)):
            # Pick this dish unless its left neighbour was just picked.
            if dishes[i] == kind and (i == 0 or picked[i - 1] == 0):
                picked[i] = 1
                picks += 1
        if picks > best_picks:
            best, best_picks = kind, picks
    return best
