def filter_restaurants(restaurants, vegan_friendly, max_price, max_distance):
    # Wrong on purpose: a vegan_friendly of 0 keeps only the restaurants that are not vegan-friendly.
    kept = [r for r in restaurants
            if r[2] == vegan_friendly and r[3] <= max_price and r[4] <= max_distance]
    kept.sort(key=lambda r: (-r[1], -r[0]))
    return [r[0] for r in kept]
