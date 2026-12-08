def filter_restaurants(restaurants, vegan_friendly, max_price, max_distance):
    kept = [r for r in restaurants
            if (vegan_friendly == 0 or r[2] == 1) and r[3] <= max_price and r[4] <= max_distance]
    kept.sort(key=lambda r: (-r[1], -r[0]))
    return [r[0] for r in kept]
