def smallest_good_number(fronts, backs):
    on_front = set(fronts)
    best = 0
    for b in backs:
        if b not in on_front and (best == 0 or b < best):
            best = b
    return best
