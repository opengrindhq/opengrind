def best_dish_type(dishes: list[int]) -> int:
    # Wrong on purpose: one pick per block of equal neighbours, however long the block.
    counts: dict[int, int] = {}
    for i, dish in enumerate(dishes):
        if i == 0 or dishes[i - 1] != dish:
            counts[dish] = counts.get(dish, 0) + 1
    return max(counts, key=lambda d: (counts[d], -d))
