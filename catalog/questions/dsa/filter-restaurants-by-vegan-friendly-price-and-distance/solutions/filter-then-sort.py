def filter_restaurants(restaurants, vegan_friendly, max_price, max_distance):
    kept = []
    for r in restaurants:
        vegan_ok = vegan_friendly == 0 or r[2] == 1
        if vegan_ok and r[3] <= max_price and r[4] <= max_distance:
            kept.append(r)

    in_order = sorted(kept, key=lambda r: (-r[1], -r[0]))  # highest rating first, then highest id
    ids = []
    for r in in_order:
        ids.append(r[0])
    return ids
