def best_dish_type(dishes: list[int]) -> int:
    # Wrong on purpose: counts every dish of a type, even the ones that touch.
    counts: dict[int, int] = {}
    for dish in dishes:
        counts[dish] = counts.get(dish, 0) + 1
    return max(counts, key=lambda d: (counts[d], -d))
