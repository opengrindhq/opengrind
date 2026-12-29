def filter_restaurants(restaurants, vegan_friendly, max_price, max_distance):
    kept = []
    for r in restaurants:
        vegan_ok = vegan_friendly == 0 or r[2] == 1
        if vegan_ok and r[3] <= max_price and r[4] <= max_distance:
            kept.append(r)

    ids = []
    taken = [False] * len(kept)
    while len(ids) < len(kept):
        left = len(kept) - len(ids)  # how many restaurants this pass looks at
        best = -1
        for i in range(len(kept)):
            if taken[i]:
                continue
            if best == -1 or (kept[i][1], kept[i][0]) > (kept[best][1], kept[best][0]):
                best = i
        taken[best] = True
        pick = kept[best]
        ids.append(pick[0])
    return ids
